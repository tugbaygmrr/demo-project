namespace ProductManagementPanel.Models;

/// <summary>
/// Central place for role names so we never sprinkle magic strings across
/// controllers and services (avoids typo-driven authorization bugs).
/// </summary>
public static class Roles
{
    public const string Admin = "Admin";
    public const string User = "User";

    public static readonly string[] All = { Admin, User };
}

/// <summary>
/// Canonical action types recorded in the audit log.
/// </summary>
public static class AuditActions
{
    public const string ProductCreated = "Ürün Eklendi";
    public const string ProductUpdated = "Ürün Güncellendi";
    public const string ProductDeleted = "Ürün Silindi";
    public const string UserLogin = "Kullanıcı Girişi";
    public const string UserLogout = "Kullanıcı Çıkışı";
    public const string CategoryCreated = "Kategori Eklendi";
    public const string CategoryUpdated = "Kategori Güncellendi";
    public const string CategoryDeleted = "Kategori Silindi";
    public const string UserUpdated = "Kullanıcı Güncellendi";
    public const string UserDeleted = "Kullanıcı Silindi";
    public const string StockIn = "Stok Girişi";
    public const string StockOut = "Stok Çıkışı";
    public const string SupplierCreated = "Tedarikçi Eklendi";
    public const string SupplierUpdated = "Tedarikçi Güncellendi";
    public const string SupplierDeleted = "Tedarikçi Silindi";
}

/// <summary>App-wide stock thresholds.</summary>
public static class StockSettings
{
    /// <summary>Products with stock below this are treated as "low".</summary>
    public const int LowStockThreshold = 20;
}

/// <summary>
/// Predefined product categories used to power the filter dropdown and
/// the create/edit forms. Kept as a static list to avoid overengineering
/// (a full Category entity/table would be premature here).
/// </summary>
public static class ProductCategories
{
    public static readonly string[] All =
    {
        "CNC Tezgahları",
        "Torna Tezgahları",
        "Freze Tezgahları",
        "Kaynak Makineleri",
        "Hidrolik Sistemler",
        "Pnömatik Sistemler",
        "Kompresörler",
        "Jeneratörler",
        "Kesici Takımlar",
        "Ölçüm Cihazları",
        "Yedek Parça"
    };
}
