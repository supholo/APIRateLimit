using System;
using RateLimiterApi.core.Abstractions;

namespace RateLimiterApi.Infrastructure.Clock
{
	/// <summary>
	/// Retrurn real UTC Time for sliding Window
	/// </summary>
	public class SystemClock : ISystemClock
	{
		public static readonly SystemClock Instance = new();
		public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
	}
}

