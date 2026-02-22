using System;
using RateLimiterApi.core.Domain;

namespace RateLimiterApi.core.Abstractions
{
	/// <summary>
	/// contract for Client registration Store
	/// </summary>
	public interface IClientRepository
	{
		ValueTask<Client> UpsertAsync(Client client, CancellationToken ct = default);
		ValueTask<Client?> FindAsync(string clientId, CancellationToken ct = default);
		ValueTask<bool> ExistAsync(string clientID, CancellationToken ct = default);
		IAsyncEnumerable<Client> GetAllAsync(CancellationToken ct = default);
	}
}

