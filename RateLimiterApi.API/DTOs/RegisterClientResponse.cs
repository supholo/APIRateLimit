using System;
using System.Text.Json.Serialization;

namespace RateLimiterApi.API.DTOs
{
	public class RegisterClientResponse
	{
        [JsonPropertyName("clientId")]
        public string ClinetId { get; init; }

        [JsonPropertyName("limitPerMinute")]
        public int LimitPerMinute { get; init; }

        [JsonPropertyName("registeredAt")]
        public DateTimeOffset RegisteredAt { get; init; }

        [JsonPropertyName("message")]
        public string Message { get; init; } = string.Empty;
	}
}

