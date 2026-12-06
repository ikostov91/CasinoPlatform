using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace CasinoPlatform.Client;

internal static class Program
{
    private const string ExitMessage = "Thank you for playing! Hope to see you again soon.";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private static async Task Main()
    {
        var settings = LoadSettings();

        using var walletClient = new HttpClient { BaseAddress = new Uri(settings.WalletBaseAddress) };
        using var gameClient = new HttpClient { BaseAddress = new Uri(settings.GameBaseAddress) };

        Console.WriteLine("Enter player id:");
        var playerIdText = Console.ReadLine();
        if (playerIdText is null || !Guid.TryParse(playerIdText, out var playerId))
        {
            return;
        }

        var balance = await EnsureWalletAsync(walletClient, playerId);

        while (true)
        {
            var line = Console.ReadLine();
            if (line is null || line.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            var parts = line.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (parts.Length == 0)
            {
                continue;
            }

            var command = parts[0].ToLowerInvariant();
            var amountText = parts.Length > 1 ? parts[1] : null;

            if (command is not ("deposit" or "bet" or "withdraw"))
            {
                Console.WriteLine("Unknown command.");
                continue;
            }

            if (!decimal.TryParse(amountText, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount))
            {
                continue;
            }

            amount = decimal.Round(amount, 2);

            try
            {
                switch (command)
                {
                    case "deposit":
                        using (var depositResponse = await walletClient.PostAsJsonAsync(
                            "api/wallet/deposit",
                            new { playerId, amount, operationId = Guid.NewGuid() },
                            JsonOptions))
                        {
                            depositResponse.EnsureSuccessStatusCode();
                            var wallet = await depositResponse.Content.ReadFromJsonAsync<WalletResponse>(JsonOptions);
                            balance = wallet!.Balance;
                            Console.WriteLine(
                                $"Your deposit of {Format(amount)} was successful. " +
                                $"Your current balance is: {Format(balance)}");
                        }
                        break;

                    case "withdraw":
                        using (var withdrawResponse = await walletClient.PostAsJsonAsync(
                            "api/wallet/withdraw",
                            new { playerId, amount, operationId = Guid.NewGuid() },
                            JsonOptions))
                        {
                            withdrawResponse.EnsureSuccessStatusCode();
                            var wallet = await withdrawResponse.Content.ReadFromJsonAsync<WalletResponse>(JsonOptions);
                            balance = wallet!.Balance;
                            Console.WriteLine(
                                $"Your withdrawal of {Format(amount)} was successful. " +
                                $"Your current balance is: {Format(balance)}");
                        }
                        break;

                    case "bet":
                        using (var betResponse = await gameClient.PostAsJsonAsync(
                            "api/game/rounds",
                            new { playerId, operationId = Guid.NewGuid(), betAmount = amount },
                            JsonOptions))
                        {
                            betResponse.EnsureSuccessStatusCode();
                            var round = await betResponse.Content.ReadFromJsonAsync<RoundResponse>(JsonOptions);
                            balance = round!.BalanceAfter ?? balance - amount + round.WinAmount;

                            if (round.Outcome == "Win")
                            {
                                Console.WriteLine(
                                    $"Congrats - you won {Format(round.WinAmount)}! " +
                                    $"Your current balance is: {Format(balance)}");
                            }
                            else if (round.Outcome == "Loss")
                            {
                                Console.WriteLine(
                                    $"Sorry - you lost {Format(amount)}! " +
                                    $"Your current balance is: {Format(balance)}");
                            }
                            else
                            {
                                Console.WriteLine(
                                    $"Your bet was rejected. Your current balance is: {Format(round.BalanceAfter ?? 0)}");
                            }
                        }
                        break;
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine($"Something went wrong: {exception.Message}");
            }
        }

        Console.WriteLine(ExitMessage);
    }

    private static Settings LoadSettings()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<Settings>(json, JsonOptions)
            ?? throw new InvalidOperationException("The client configuration is invalid.");
    }

    private static async Task<decimal> EnsureWalletAsync(HttpClient walletClient, Guid playerId)
    {
        using (var createResponse = await walletClient.PostAsJsonAsync(
            "api/wallet",
            new { playerId },
            JsonOptions))
        {
            if (createResponse.StatusCode != HttpStatusCode.Conflict)
            {
                createResponse.EnsureSuccessStatusCode();
            }
        }

        using var getResponse = await walletClient.GetAsync($"api/wallet/{playerId}");
        getResponse.EnsureSuccessStatusCode();

        var wallet = await getResponse.Content.ReadFromJsonAsync<WalletResponse>(JsonOptions);
        return wallet!.Balance;
    }

    private static string Format(decimal amount)
    {
        var format = amount == decimal.Truncate(amount) ? "0" : "0.00";
        return "$" + amount.ToString(format, CultureInfo.InvariantCulture);
    }

    private sealed class Settings
    {
        public string WalletBaseAddress { get; set; } = string.Empty;

        public string GameBaseAddress { get; set; } = string.Empty;
    }

    private sealed record WalletResponse(Guid PlayerId, decimal Balance);

    private sealed record RoundResponse(
        string Status,
        string? Outcome,
        decimal WinAmount,
        decimal? BalanceAfter);
}
