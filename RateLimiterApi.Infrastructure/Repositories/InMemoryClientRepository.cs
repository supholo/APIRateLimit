using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using RateLimiterApi.core.Abstractions;
using RateLimiterApi.core.Domain;

namespace RateLimiterApi.Infrastructure.Repositories
{
	public class InMemoryClientRepository : IClientRepository
	{
        /// <summary>
        /// Lock free, concurrent in-memory client store backed by ConcurrentDictionary
        /// </summary>
        ///

        private readonly ConcurrentDictionary<string, Client> _clients = new(StringComparer.OrdinalIgnoreCase);

		public InMemoryClientRepository()
		{
		}

        public ValueTask<bool> ExistAsync(string clientID, CancellationToken ct = default) =>
            ValueTask.FromResult(_clients.ContainsKey(clientID));

        public ValueTask<Client?> FindAsync(string clientId, CancellationToken ct = default)
        {
            _clients.TryGetValue(clientId, out var client);
            return ValueTask.FromResult(client);
        }

        public async IAsyncEnumerable<Client> GetAllAsync([EnumeratorCancellation] CancellationToken ct = default)
        {
            foreach (var client in _clients.Values.ToArray())
            {
                ct.ThrowIfCancellationRequested();
                yield return client;
                await Task.Yield(); // Cooperative multitasking; avoid blocking the thread pool
            }
        }

        public ValueTask<Client> UpsertAsync(Client client, CancellationToken ct = default)
        {
            _clients[client.ClientId] = client;
            return ValueTask.FromResult(client);
        }
    }
}

