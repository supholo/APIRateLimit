using System;
using RateLimiterApi.core.Domain;

namespace RateLimiterApi.core.Abstractions
{
	/// <summary>
	/// Contract for the rate-limiting algorithm.
	/// </summary>
	public interface IRateLimitStratergy
	{
		ValueTask<RateLimitResult> CheckAndRecordAsync(string clientId, int limitPerMinute, CancellationToken ct = default);
		ValueTask PurgeExpiredAsync(CancellationToken ct = default);
	}
}

