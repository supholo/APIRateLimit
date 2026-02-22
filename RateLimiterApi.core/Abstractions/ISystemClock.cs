using System;
namespace RateLimiterApi.core.Abstractions
{
	public interface ISystemClock
	{
		DateTimeOffset UtcNow { get; }
	}
}

