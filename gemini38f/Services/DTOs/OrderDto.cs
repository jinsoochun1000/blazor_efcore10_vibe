using System.ComponentModel.DataAnnotations;
using BlazorEfCoreTutorial.Domain.Enums;

namespace BlazorEfCoreTutorial.Services.DTOs;

public class OrderDto
{
    public long Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;

    // Complex Property (배송지)
    public string PostalCode { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string DetailAddress { get; set; } = string.Empty;
    public string? Note { get; set; }

    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime OrderDate { get; set; }
    public string? Notes { get; set; }
    public byte[] RowVersion { get; set; } = [];

    public List<OrderItemDto> Items { get; set; } = [];
}

public class OrderItemDto
{
    public long Id { get; set; }
    public long ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal SubTotal { get; set; }
}

public class OrderCreateDto
{
    [Required(ErrorMessage = "주문자명을 입력해주세요.")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "연락처를 입력해주세요.")]
    public string CustomerPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "우편번호를 입력해주세요.")]
    public string PostalCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "기본 주소를 입력해주세요.")]
    public string Street { get; set; } = string.Empty;

    public string DetailAddress { get; set; } = string.Empty;
    public string? Note { get; set; }

    public List<OrderItemCreateDto> Items { get; set; } = [];
}

public class OrderItemCreateDto
{
    public long ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; } = 1;
}
