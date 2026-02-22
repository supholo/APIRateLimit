using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RateLimiterApi.core.Abstractions;
using RateLimiterApi.Infrastructure.BackgroundServices;
using RateLimiterApi.Infrastructure.Clock;
using RateLimiterApi.Infrastructure.RateLimiting;
using RateLimiterApi.Infrastructure.Repositories;
using static RateLimiterApi.Infrastructure.BackgroundServices.RateLimitPurgeService;

namespace RateLimiterApi.Infrastructure
{
	public static class InfrastructureServiceCollectionExtensions
	{

		public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddSingleton<ISystemClock, SystemClock>();
			services.AddSingleton<IClientRepository, InMemoryClientRepository>();
			services.AddSingleton<IRateLimitStratergy, SlidingWindowRateLimitStartergy>();
			services.Configure<PurgeOptions>(options => configuration.GetSection(PurgeOptions.SectionName));
			services.AddHostedService<RateLimitPurgeService>();

			return services;
		}
	}
}

