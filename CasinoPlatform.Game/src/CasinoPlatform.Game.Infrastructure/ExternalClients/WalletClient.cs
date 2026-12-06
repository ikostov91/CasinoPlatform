using CasinoPlatform.Game.Application.Interfaces.ExternalServices;
using CasinoPlatform.Game.Application.Models;
using CasinoPlatform.Game.Domain.Entities;
using CasinoPlatform.Game.Domain.Enums;
using CasinoPlatform.Game.Infrastructure.Configurations;
using CasinoPlatform.Game.Infrastructure.ExternalClients.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly.CircuitBreaker;
using Polly.Timeout;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace CasinoPlatform.Game.Infrastructure.ExternalClients;

public class WalletClient(
    HttpClient httpClient,
    ILogger<WalletClient> logger,
    IOptions<WalletClientConfiguration> walletConfig) : IWalletClient
{
    private readonly JsonSerializerOptions JsonSerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task<WalletSettlementResultDto?> SettleRoundAsync(GameRound round, CancellationToken ct)
    {
        var requestMessage = new HttpRequestMessage(HttpMethod.Post, walletConfig.Value.BetSettlementPath);

        var body = new SettleRoundRequestDto
        {
            PlayerId = round.PlayerId,
            BetAmount = round.BetAmount,
            WinAmount = round.WinAmount,
            OperationId = round.OperationId
        };
        requestMessage.Content = JsonContent.Create(body);

        try
        {
            var response = await httpClient.SendAsync(requestMessage, ct);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogError(
                    "External API returned error for request {RequestUrl} with status code {StatusCode}",
                    requestMessage.RequestUri,
                    response.StatusCode);

                if (response.StatusCode == HttpStatusCode.UnprocessableEntity)
                    return WalletSettlementResultDto.Rejected(round.PlayerId, SettlementOutcome.InsufficientBalance);

                if (response.StatusCode == HttpStatusCode.Conflict)
                    return WalletSettlementResultDto.Rejected(round.PlayerId, SettlementOutcome.DuplicateOperation);

                return WalletSettlementResultDto.Rejected(round.PlayerId);
            }

            string responseContent = await response.Content.ReadAsStringAsync(ct);
            if (string.IsNullOrWhiteSpace(responseContent))
            {
                logger.LogError("External API returned null for request {RequestUrl}", requestMessage.RequestUri);
                return default;
            }

            return JsonSerializer.Deserialize<WalletSettlementResultDto>(responseContent, JsonSerializerOptions);
        }
        catch (OperationCanceledException ex) when (ct.IsCancellationRequested)
        {
            logger.LogInformation(
                ex,
                "Wallet settlement for operation {OperationId} was canceled by the caller.",
                round.OperationId);
            throw;
        }
        catch (BrokenCircuitException ex)
        {
            logger.LogError(
                ex,
                "Wallet client circuit breaker is open. Settlement for operation {OperationId} was not sent.",
                round.OperationId);
            return default;
        }
        catch (TimeoutRejectedException ex)
        {
            logger.LogError(
                ex, "Wallet request timed out while settling operation {OperationId}.", round.OperationId);
            return default;
        }
        
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Error occurred while calling the wallet for operation {OperationId}.", round.OperationId);
            return default;
        }
        catch (JsonException ex)
        {
            logger.LogError(
                ex, "Wallet returned an invalid response for operation {OperationId}.", round.OperationId);
            return default;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An external api error occurred while settling the round.");
            throw;
        }
    }
}
