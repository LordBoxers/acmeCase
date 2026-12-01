using Acme.Integration.Api.Models;

namespace Acme.Integration.Api.Services;

public interface IOrderTransformer
{
    Task<OrderPayload> TransformAsync(OrderPayload payload, CancellationToken ct = default);
}

public class OrderTransformer(ISalesRepService salesRepService) : IOrderTransformer
{
    public async Task<OrderPayload> TransformAsync(OrderPayload payload, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(payload);
        
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        TransformDeliveryDates(payload, today);
        ApplyDefaultFreight(payload);
        StripPrefixForSwedishOrders(payload);
        await AssignSalesRepAsync(payload, ct);

        return payload;
    }

    private static void TransformDeliveryDates(OrderPayload payload, DateOnly today)
    {
        if (!string.Equals(payload.Iteration, "first", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var newDate = AddTwoBusinessDays(today).ToString("yyyy-MM-dd");

        foreach (var product in payload.Products)
        {
            if (DateOnly.TryParse(product.DeliveryDate?.Value, out var deliveryDate)
                && deliveryDate < today)
            {
                product.DeliveryDate.Value = newDate;
            }
        }
    }
    
    private static DateOnly AddTwoBusinessDays(DateOnly date) => date.DayOfWeek switch
    {
        DayOfWeek.Thursday or DayOfWeek.Friday => date.AddDays(4),
        DayOfWeek.Saturday => date.AddDays(3),
        _ => date.AddDays(2)
    };
    
    private static void ApplyDefaultFreight(OrderPayload payload)
    {
        if (!string.Equals(payload.Intent, "request-simple-quote", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        foreach (var product in payload.Products)
        {
            if (string.IsNullOrWhiteSpace(product.UnitPrice.Value))
            {
                product.UnitPrice.Value = "50";
            }
        }
    }

    private static void StripPrefixForSwedishOrders(OrderPayload payload)
    {
        var isTargetIteration = string.Equals(payload.Iteration, "first", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(payload.Iteration, "refresh", StringComparison.OrdinalIgnoreCase);
        
        var isTargetArea = string.Equals(payload.Area.Name, "SE1", StringComparison.OrdinalIgnoreCase)
                            || string.Equals(payload.Area.Name, "SE2", StringComparison.OrdinalIgnoreCase);
        
        if (!isTargetIteration || !isTargetArea)
        {
            return;
        }

        foreach (var product in payload.Products)
        {
            if (product.ProductNumber.Value.StartsWith("BP"))
            {
                product.ProductNumber.Value = product.ProductNumber.Value.Substring(2);
            }
        }
    }
    
    private async Task AssignSalesRepAsync(OrderPayload payload, CancellationToken ct)
    {
        var cacheKey = payload.Header.AccountId.Value;
        payload.Header.SalesRep = await salesRepService.GetOrAssignSalesRepAsync(cacheKey, ct);
    }
}
