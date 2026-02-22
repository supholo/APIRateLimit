using System;
namespace RateLimiterApi.core.Domain
{
	public record Client
	{
		public string ClientId { get; init; }
		public int LimitPerMinute { get; init; }
		public DateTimeOffset RegisteredAt { get; init; }

		public Client(string clientId, int limitPerMinute)
		{
			ArgumentException.ThrowIfNullOrEmpty(clientId);
			ClientId = clientId.Trim().ToLowerInvariant();
			LimitPerMinute = limitPerMinute;
			RegisteredAt = DateTimeOffset.UtcNow;
		}
	}
}

