namespace AdminApi.Entities;

public static class Roles
{
    public const string Farmer = "Farmer";
    public const string Supplier = "Supplier";
    public const string Officer = "Officer";
    public const string Admin = "Admin";

    public static readonly string[] All = [Farmer, Supplier, Officer, Admin];
}