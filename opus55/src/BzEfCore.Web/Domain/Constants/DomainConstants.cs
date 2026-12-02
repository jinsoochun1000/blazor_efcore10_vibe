namespace BzEfCore.Web.Domain.Constants;

/// <summary>공통코드 그룹 코드 상수 (TB_COMM_CODE_GROUP.GroupCode)</summary>
public static class CodeGroups
{
    public const string Position = "POSITION";
    public const string EmpStatus = "EMP_STATUS";
    public const string CustType = "CUST_TYPE";
    public const string CustGrade = "CUST_GRADE";
    public const string Region = "REGION";
    public const string OrderStatus = "ORDER_STATUS";
    public const string PayMethod = "PAY_METHOD";
    public const string Unit = "UNIT";
    public const string Bank = "BANK";
}

/// <summary>주문 상태 코드 (ORDER_STATUS 그룹)</summary>
public static class OrderStatuses
{
    public const string Received = "RECEIVED";
    public const string Confirmed = "CONFIRMED";
    public const string Shipping = "SHIPPING";
    public const string Delivered = "DELIVERED";
    public const string Canceled = "CANCELED";
}

/// <summary>재직 상태 코드 (EMP_STATUS 그룹)</summary>
public static class EmpStatuses
{
    public const string Active = "ACTIVE";
    public const string Leave = "LEAVE";
    public const string Retired = "RETIRED";
    public const string Probation = "PROBATION";
}

/// <summary>EF Core 10 Named Query Filter 이름</summary>
public static class QueryFilterNames
{
    public const string SoftDelete = "SoftDelete";
}

/// <summary>ASP.NET Core Identity 역할</summary>
public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string User = "User";
}

/// <summary>Claims 기반 인가 정책</summary>
public static class AppPolicies
{
    /// <summary>기준정보(공통코드 등) 쓰기 권한: Admin 역할 또는 permission=master.write 클레임</summary>
    public const string MasterWrite = "MasterWrite";

    public const string PermissionClaimType = "permission";
    public const string MasterWritePermission = "master.write";
}
