namespace CasinoPlatform.Game.Infrastructure.Configurations;

public class HttpClientResilienceConfiguration
{
    public int MaxRetryAttempts { get; set; } = 3;

    public bool UseJitter { get; set; } = true;

    public double CircuitBreakerFailureRatio { get; set; } = 0.5;

    public int CircuitBreakerSamplingDurationSeconds { get; set; } = 30;

    public int CircuitBreakerMinimumThroughput { get; set; } = 5;

    public double CircuitBreakerBreakDurationSeconds { get; set; } = 10;

    public int RequestTimeoutSeconds { get; set; } = 5;
}
