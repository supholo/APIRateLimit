using System;
using System.Text.Json.Serialization;

namespace RateLimiterApi.API.DTOs
{
	public class AllowResponse
	{
        [JsonPropertyName("allowed")]
        public bool Allowed { get; init; }

        [JsonPropertyName("remaining")]
        public int Remaining { get; init; }

        [JsonPropertyName("limit")]
        public int Limit { get; init; }

        [JsonPropertyName("windowResetAt")]
        public DateTimeOffset WindowResetAt { get; init; }
	}
}

