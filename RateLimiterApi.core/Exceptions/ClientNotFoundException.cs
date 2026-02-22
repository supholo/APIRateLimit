using System;
namespace RateLimiterApi.core.Exceptions
{
	public class ClientNotFoundException : Exception
	{
        public string ClientId { get; }
        public ClientNotFoundException(string clientId) : base($"Client '{clientId}' is not registered.")
        {
            ClientId = clientId;

        }
    }
}

