using CasinoPlatform.Game.Application.Interfaces.ExternalServices;
using CasinoPlatform.Game.Application.Models;
using CasinoPlatform.Game.Domain.Entities;
using CasinoPlatform.Game.Infrastructure.Configurations;
using CasinoPlatform.Game.Infrastructure.ExternalClients.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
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
                return default;
            }

            string responseContent = await response.Content.ReadAsStringAsync(ct);
            if (string.IsNullOrWhiteSpace(responseContent))
            {
                logger.LogError("External API returned null for request {RequestUrl}", requestMessage.RequestUri);
                return default;
            }

            return JsonSerializer.Deserialize<WalletSettlementResultDto>(responseContent, JsonSerializerOptions);
        }
        // TODO catch specific resilience errors
        catch (Exception ex)
        {
            logger.LogError(ex, "An external api error occurred while settling the round.");
            throw;
        }
    }
}
