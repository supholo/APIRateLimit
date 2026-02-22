using System;
using System.Text.Json.Serialization;

namespace RateLimiterApi.API.DTOs
{
	public class RegisterClientRequest
	{
		[JsonPropertyName("clientId")]
		public string ClinetId { get; init; }

		[JsonPropertyName("limitperMinute")]
		public int LimitPerMinute { get; init; }
	}
}

