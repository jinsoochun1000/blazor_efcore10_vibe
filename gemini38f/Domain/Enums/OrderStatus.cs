namespace BlazorEfCoreTutorial.Domain.Enums;

public enum OrderStatus
{
    Pending = 1,     // 주문접수
    Paid = 2,        // 결제완료
    Shipped = 3,     // 배송중
    Delivered = 4,   // 배송완료
    Cancelled = 5    // 주문취소
}
