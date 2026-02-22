using System;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RateLimiterApi.core.Abstractions;

namespace RateLimiterApi.Infrastructure.BackgroundServices
{
	public class RateLimitPurgeService : BackgroundService
	{
		private readonly IRateLimitStratergy _stratergy;
		private readonly PurgeOptions _options;
		private readonly ILogger<RateLimitPurgeService> _logger;
		public RateLimitPurgeService(IRateLimitStratergy stratergy, IOptions<PurgeOptions> options, ILogger<RateLimitPurgeService> logger)
		{
			_stratergy = stratergy;
			_options = options.Value;
			_logger = logger;
		}

		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			using var timer = new PeriodicTimer(_options.Interval);
			while (!stoppingToken.IsCancellationRequested)
			{
				try
				{
					await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false);
					await _stratergy.PurgeExpiredAsync(stoppingToken).ConfigureAwait(false);
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "Unexpected error while Purging");
				}
			}
		}

		public sealed class PurgeOptions
		{
			public const string SectionName = "RateLimiting:Purge";
			public TimeSpan Interval { get; set; }
		}
	}
}

