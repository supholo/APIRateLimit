using System;
namespace RateLimiterApi.core.Domain
{
	public record RateLimitResult
	{
		public bool Allowed { get; init; }
		public int Remaining { get; init; }
		public int Limit { get; init; }
		public DateTimeOffset WindowResetAt { get; init; }
		public long RetryAfterSeconds { get; init; }

		public static RateLimitResult Allow(int remaining, int limit, DateTimeOffset resetAt) => new()
		{
			Allowed = true,
			Remaining = remaining,
			Limit = limit,
			WindowResetAt = resetAt
		};
		public static RateLimitResult Deny(int limit, DateTimeOffset resetAt) => new()
		{
			Allowed = false,
			Remaining = 0,
			Limit = limit,
			WindowResetAt = resetAt,
			RetryAfterSeconds = Math.Max(0, (long)(resetAt - DateTimeOffset.UtcNow).TotalSeconds)
		};
	}
}

