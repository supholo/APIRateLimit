using System;
namespace RateLimiterApi.core.Exceptions
{
	public class ClientAlreadyExistException : Exception
	{
		public string ClientId { get; }

		public ClientAlreadyExistException(string clientId) : base($"Client '{clientId}' is already registered.")
		{
			ClientId = clientId;

		}
	}
}

