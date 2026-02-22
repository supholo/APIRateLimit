using System;
namespace RateLimiterApi.API.DTOs
{
	public class ErrorResponse
	{
		public string Type { get; init; } = string.Empty;
		public int Status { get; init; }
		public string Title { get; init; } = string.Empty;
		public string? Details { get; init; }
		public IDictionary<string, string[]>? Errors { get; init; }

	}
}

