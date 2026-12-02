namespace CleanBlazorEfCore.Application.DTOs.Dashboard;

public class DashboardSummaryDto
{
    public int TotalProducts { get; set; }
    public int ActiveProducts { get; set; }
    public int OutOfStockProducts { get; set; }
    public int TotalCategories { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalStockUnits { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public decimal AverageUnitPrice { get; set; }
}
