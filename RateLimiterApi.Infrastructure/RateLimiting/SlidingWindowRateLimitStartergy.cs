using System;
using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using RateLimiterApi.core.Abstractions;
using RateLimiterApi.core.Domain;

namespace RateLimiterApi.Infrastructure.RateLimiting
{
	public class SlidingWindowRateLimitStartergy : IRateLimitStratergy
	{
        private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);
        private readonly ConcurrentDictionary<string, ClientState> _states = new(StringComparer.OrdinalIgnoreCase);
        private readonly ISystemClock _clock;
        private readonly ILogger<SlidingWindowRateLimitStartergy> _logger;
		public SlidingWindowRateLimitStartergy(ISystemClock clock, ILogger<SlidingWindowRateLimitStartergy> logger)
		{
            _clock = clock;
            _logger = logger;
		}

        public async ValueTask<RateLimitResult> CheckAndRecordAsync(string clientId, int limitPerMinute, CancellationToken ct = default)
        {
            var state = _states.GetOrAdd(clientId, _=> new ClientState(limitPerMinute));
            var now = _clock.UtcNow;
            var windowStart = now - Window;
            var resetAt = now + Window;

            await state.Lock.WaitAsync(ct).ConfigureAwait(false);

            try
            {
                state.EnsureCapacity(limitPerMinute);
                state.LastAccessed = now;
                var ticks = now.UtcTicks;
                var windowStartTicks = windowStart.UtcTicks;

                var slots = state.Slots;

                int count = 0;
                int oldestSlotIndex = state.HeadIndex;
                long oldestTick = long.MaxValue;

                for (int i = 0; i < slots.Length; i++)
                {
                    if (slots[i] > windowStartTicks)
                    {
                        count++;
                        if (slots[i] < oldestTick)
                        {
                            oldestTick = slots[i];
                        }
                    }
                }

                //Calculate actual window reset based on oldest request in window
                if (oldestTick != long.MaxValue)
                {
                    resetAt = new DateTimeOffset(oldestTick, TimeSpan.Zero) + Window;
                }

                if (count >= limitPerMinute)
                {
                    return RateLimitResult.Deny(limitPerMinute, resetAt);
                }

                //Write current Timestamp into the oldest slots
                slots[state.HeadIndex] = ticks;
                state.HeadIndex = (state.HeadIndex + 1) % slots.Length;

                int remaining = limitPerMinute - count - 1;
                return RateLimitResult.Allow(remaining, limitPerMinute, now + Window);
            }
            finally
            {
                state.Lock.Release();
            }
        }

        public async ValueTask PurgeExpiredAsync(CancellationToken ct = default)
        {
            var expiryCutOff = _clock.UtcNow - TimeSpan.FromMinutes(5); //5 minutes Idle = evict
            var purged = 0;

            foreach(var (key, state) in _states)
            {
                ct.ThrowIfCancellationRequested();
                if(state.LastAccessed < expiryCutOff)
                {
                    await state.Lock.WaitAsync(ct).ConfigureAwait(false);
                    try
                    {
                        if(state.LastAccessed < expiryCutOff)
                        {
                            _states.TryRemove(key, out _);
                            state.Dispose();
                            purged++;
                        }
                    }
                    finally
                    {
                        if (!state.IsDisposed)
                            state.Lock.Release()
;                    }
                }
            }

        }

        public sealed class ClientState : IDisposable
        {
            public SemaphoreSlim Lock { get; } = new(1, 1);
            public long[] Slots;
            public int HeadIndex { get; set; }
            public DateTimeOffset LastAccessed { get; set; } = DateTimeOffset.UtcNow;
            public bool IsDisposed { get; private set; }

            public ClientState(int limit)
            {
                Slots = new long[limit];
            }

            public void EnsureCapacity(int limit)
            {
                if (Slots.Length = limit)
                    return;

                Array.Resize(ref Slots, limit);
                HeadIndex = HeadIndex % limit; // Guard head against out-of-range after shrink.
            }

            public void Dispose()
            {
                IsDisposed = true;
                Lock.Dispose();
            }
        }
    }
}

