using BlazorEfCoreTutorial.Domain.Entities;
using BlazorEfCoreTutorial.Domain.Enums;
using BlazorEfCoreTutorial.Infrastructure.Data;
using BlazorEfCoreTutorial.Services.DTOs;
using BlazorEfCoreTutorial.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BlazorEfCoreTutorial.Services.Implementations;

public class OrderService(
    IDbContextFactory<AppDbContext> contextFactory,
    ILogger<OrderService> logger) : IOrderService
{
    public async Task<PagedResult<OrderDto>> GetOrdersAsync(GridDataRequest request, CancellationToken ct = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(ct);

        var query = context.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(o =>
                o.OrderNumber.Contains(term) ||
                o.CustomerName.Contains(term) ||
                o.CustomerPhone.Contains(term) ||
                o.ShippingAddress.Street.Contains(term));
        }

        if (request.Status.HasValue && request.Status.Value > 0)
        {
            var statusEnum = (OrderStatus)request.Status.Value;
            query = query.Where(o => o.Status == statusEnum);
        }

        var totalCount = await query.CountAsync(ct);

        query = request.SortLabel switch
        {
            nameof(OrderDto.OrderNumber) => request.SortDescending ? query.OrderByDescending(o => o.OrderNumber) : query.OrderBy(o => o.OrderNumber),
            nameof(OrderDto.CustomerName) => request.SortDescending ? query.OrderByDescending(o => o.CustomerName) : query.OrderBy(o => o.CustomerName),
            nameof(OrderDto.TotalAmount) => request.SortDescending ? query.OrderByDescending(o => o.TotalAmount) : query.OrderBy(o => o.TotalAmount),
            nameof(OrderDto.OrderDate) => request.SortDescending ? query.OrderByDescending(o => o.OrderDate) : query.OrderBy(o => o.OrderDate),
            _ => query.OrderByDescending(o => o.OrderDate)
        };

        var items = await query
            .Skip(request.PageIndex * request.PageSize)
            .Take(request.PageSize)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                CustomerName = o.CustomerName,
                CustomerPhone = o.CustomerPhone,
                PostalCode = o.ShippingAddress.PostalCode,
                Street = o.ShippingAddress.Street,
                DetailAddress = o.ShippingAddress.DetailAddress,
                Note = o.ShippingAddress.Note,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                OrderDate = o.OrderDate,
                Notes = o.Notes,
                RowVersion = o.RowVersion,
                Items = o.Items.Select(i => new OrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity,
                    SubTotal = i.SubTotal
                }).ToList()
            })
            .ToListAsync(ct);

        return new PagedResult<OrderDto>(items, totalCount);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(long id, CancellationToken ct = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(ct);

        var o = await context.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (o == null) return null;

        return new OrderDto
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            CustomerName = o.CustomerName,
            CustomerPhone = o.CustomerPhone,
            PostalCode = o.ShippingAddress.PostalCode,
            Street = o.ShippingAddress.Street,
            DetailAddress = o.ShippingAddress.DetailAddress,
            Note = o.ShippingAddress.Note,
            TotalAmount = o.TotalAmount,
            Status = o.Status,
            OrderDate = o.OrderDate,
            Notes = o.Notes,
            RowVersion = o.RowVersion,
            Items = o.Items.Select(i => new OrderItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                SubTotal = i.SubTotal
            }).ToList()
        };
    }

    public async Task<OrderDto> CreateOrderAsync(OrderCreateDto dto, CancellationToken ct = default)
    {
        if (dto.Items.Count == 0)
        {
            throw new InvalidOperationException("주문할 상품을 최소 1개 이상 추가해야 합니다.");
        }

        await using var context = await contextFactory.CreateDbContextAsync(ct);
        await using var transaction = await context.Database.BeginTransactionAsync(ct);

        try
        {
            var orderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";

            var order = new Order
            {
                OrderNumber = orderNumber,
                CustomerName = dto.CustomerName.Trim(),
                CustomerPhone = dto.CustomerPhone.Trim(),
                ShippingAddress = new ShippingAddress(
                    dto.PostalCode.Trim(),
                    dto.Street.Trim(),
                    dto.DetailAddress.Trim(),
                    dto.Note?.Trim()),
                Status = OrderStatus.Paid,
                OrderDate = DateTime.UtcNow,
                Notes = "신규 주문 접수 및 결제완료"
            };

            decimal totalAmount = 0;

            foreach (var itemDto in dto.Items)
            {
                var product = await context.Products.FirstOrDefaultAsync(p => p.Id == itemDto.ProductId, ct);
                if (product == null)
                {
                    throw new InvalidOperationException($"상품(ID: {itemDto.ProductId})을 찾을 수 없습니다.");
                }

                if (product.StockQuantity < itemDto.Quantity)
                {
                    throw new InvalidOperationException($"'{product.Name}' 상품의 재고가 부족합니다. (현재 재고: {product.StockQuantity}개, 요청: {itemDto.Quantity}개)");
                }

                // 재고 차감
                product.StockQuantity -= itemDto.Quantity;
                if (product.StockQuantity == 0)
                {
                    product.Status = ProductStatus.SoldOut;
                }

                var subTotal = product.Price * itemDto.Quantity;
                totalAmount += subTotal;

                order.Items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = itemDto.Quantity,
                    SubTotal = subTotal
                });
            }

            order.TotalAmount = totalAmount;

            await context.Orders.AddAsync(order, ct);
            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            logger.LogInformation("주문 생성 성공: OrderNumber={OrderNumber}, Total={TotalAmount}", order.OrderNumber, order.TotalAmount);

            return await GetOrderByIdAsync(order.Id, ct)
                   ?? throw new InvalidOperationException("주문 생성 후 데이터를 읽을 수 없습니다.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(ct);
            logger.LogError(ex, "주문 생성 처리 중 오류 발생");
            throw;
        }
    }

    public async Task<bool> UpdateOrderStatusAsync(long id, OrderStatus newStatus, CancellationToken ct = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(ct);

        var order = await context.Orders.FirstOrDefaultAsync(o => o.Id == id, ct);
        if (order == null) return false;

        order.Status = newStatus;
        await context.SaveChangesAsync(ct);

        logger.LogInformation("주문 상태 변경: OrderId={OrderId}, NewStatus={NewStatus}", id, newStatus);
        return true;
    }

    public async Task<bool> CancelOrderAsync(long id, CancellationToken ct = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(ct);
        await using var transaction = await context.Database.BeginTransactionAsync(ct);

        try
        {
            var order = await context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id, ct);

            if (order == null) return false;

            if (order.Status == OrderStatus.Cancelled)
            {
                throw new InvalidOperationException("이미 취소된 주문입니다.");
            }

            if (order.Status == OrderStatus.Delivered)
            {
                throw new InvalidOperationException("이미 배송 완료된 주문은 취소할 수 없습니다.");
            }

            // 재고 복구
            foreach (var item in order.Items)
            {
                var product = await context.Products.FirstOrDefaultAsync(p => p.Id == item.ProductId, ct);
                if (product != null)
                {
                    product.StockQuantity += item.Quantity;
                    if (product.Status == ProductStatus.SoldOut && product.StockQuantity > 0)
                    {
                        product.Status = ProductStatus.Sale;
                    }
                }
            }

            order.Status = OrderStatus.Cancelled;
            order.Notes = (order.Notes ?? "") + " [주문 취소 및 재고 원복 완료]";

            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            logger.LogInformation("주문 취소 및 재고 복구 완료: OrderId={OrderId}", id);
            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(ct);
            logger.LogError(ex, "주문 취소 처리 중 오류 발생");
            throw;
        }
    }
}
