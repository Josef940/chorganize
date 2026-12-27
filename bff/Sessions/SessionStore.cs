using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Caching.Distributed;

namespace Chorganize.Bff.Sessions;

public class SessionStore : ITicketStore
{
    private readonly IDistributedCache _distributedCache;

    public SessionStore(IDistributedCache distributedCache)
    {
        _distributedCache = distributedCache;
    }

    public async Task<string> StoreAsync(AuthenticationTicket ticket)
    {
        var sessionId = Guid.NewGuid().ToString();
        await RenewAsync(sessionId, ticket);
        return sessionId;
    }

    public async Task RenewAsync(string key, AuthenticationTicket ticket)
    {
        var savedTicket = TicketSerializer.Default.Serialize(ticket);
        var cacheOptions = new DistributedCacheEntryOptions { AbsoluteExpiration = ticket.Properties.ExpiresUtc };
        await _distributedCache.SetAsync(CreateCacheKey(key), savedTicket, cacheOptions);
    }

    public async Task<AuthenticationTicket?> RetrieveAsync(string key)
    {
        var savedTicket = await _distributedCache.GetAsync(CreateCacheKey(key));
        if (savedTicket == null)
        {
            return null;
        }

        return TicketSerializer.Default.Deserialize(savedTicket);
    }

    public async Task RemoveAsync(string key)
    {
        await _distributedCache.RemoveAsync(CreateCacheKey(key));
    }

    private static string CreateCacheKey(string sessionId)
    {
        return $"session-{sessionId}";
    }
}
