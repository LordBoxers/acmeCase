using Acme.Integration.Api.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Acme.Integration.Api.Services;

public interface ISalesRepService
{
    Task<Field> GetOrAssignSalesRepAsync(string cacheKey, CancellationToken ct = default);
}

public class SalesRepService(HttpClient httpClient, IMemoryCache cache) : ISalesRepService
{
    private sealed record RandomUserResponse(List<RandomUserResult> Results);
    private sealed record RandomUserResult(string Email);
    
    public async Task<Field> GetOrAssignSalesRepAsync(string cacheKey, CancellationToken ct = default)
    {
        if (cache.TryGetValue(cacheKey, out Field? existingRep) && existingRep is not null)
        {
            return existingRep;
        }

        var response = await httpClient.GetFromJsonAsync<RandomUserResponse>("https://randomuser.me/api", ct);
        var email = response?.Results.FirstOrDefault()?.Email
                    ?? throw new InvalidOperationException("Kunne ikke hente en sales rep fra randomuser.me.");

        var salesRep = new Field
        {
            Id = Guid.NewGuid().ToString(),
            Value = email
        };

        cache.Set(cacheKey, salesRep);
        return salesRep;
    }
}