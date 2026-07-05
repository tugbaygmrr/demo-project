using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProductManagementPanel.Models;

namespace ProductManagementPanel.Data;

/// <summary>
/// Applies pending migrations and seeds baseline data (roles, admin user,
/// sample products) on startup. Idempotent — safe to run on every boot.
/// </summary>
public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config, ILogger logger)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // 1. Ensure the database exists and is on the latest migration.
        await context.Database.MigrateAsync();

        // 2. Seed roles.
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                logger.LogInformation("Seeded role {Role}", role);
            }
        }

        // 3. Seed the default admin account from configuration.
        var adminEmail = config["SeedAdmin:Email"] ?? "admin@productpanel.com";
        var adminPassword = config["SeedAdmin:Password"] ?? "Admin123!";

        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = "Sistem Yöneticisi"
            };

            var result = await userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, Roles.Admin);
                logger.LogInformation("Seeded admin account {Email}", adminEmail);
            }
            else
            {
                logger.LogError("Failed to seed admin: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        // 4. Seed a handful of sample products for a non-empty dashboard.
        // Seed categories (master data) when empty.
        if (!await context.Categories.AnyAsync())
        {
            context.Categories.AddRange(SeedCategories(adminEmail));
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded categories");
        }

        // Seed sample suppliers when empty.
        if (!await context.Suppliers.AnyAsync())
        {
            context.Suppliers.AddRange(
                new Supplier { Name = "Anadolu Makine A.Ş.", ContactName = "Mehmet Yılmaz", Email = "info@anadolumakine.com", Phone = "+90 312 000 00 01", Address = "OSB, Ankara", CreatedBy = adminEmail },
                new Supplier { Name = "Ege Endüstri Ltd.", ContactName = "Ayşe Demir", Email = "satis@egeendustri.com", Phone = "+90 232 000 00 02", Address = "Çiğli, İzmir", CreatedBy = adminEmail },
                new Supplier { Name = "Marmara Hidrolik", ContactName = "Kaan Çelik", Email = "info@marmarahidrolik.com", Phone = "+90 216 000 00 03", Address = "Tuzla, İstanbul", CreatedBy = adminEmail });
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded suppliers");
        }

        // Seed sample products only when the catalog is empty (fresh database).
        if (!await context.Products.AnyAsync())
        {
            context.Products.AddRange(SampleProducts(adminEmail));
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded sample products");
        }
    }

    private static IEnumerable<Category> SeedCategories(string createdBy)
    {
        var descriptions = new Dictionary<string, string>
        {
            ["CNC Tezgahları"] = "Bilgisayar kontrollü işleme merkezleri",
            ["Torna Tezgahları"] = "Manuel ve CNC torna tezgahları",
            ["Freze Tezgahları"] = "Üniversal ve CNC freze tezgahları",
            ["Kaynak Makineleri"] = "MIG/MAG, TIG ve plazma kaynak/kesme",
            ["Hidrolik Sistemler"] = "Güç üniteleri, presler ve silindirler",
            ["Pnömatik Sistemler"] = "Silindirler ve hava hazırlama üniteleri",
            ["Kompresörler"] = "Vidalı ve pistonlu hava kompresörleri",
            ["Jeneratörler"] = "Dizel ve endüstriyel jeneratörler",
            ["Kesici Takımlar"] = "Freze çakısı, matkap ve torna kalemleri",
            ["Ölçüm Cihazları"] = "Kumpas, mikrometre ve lazer ölçüm",
            ["Yedek Parça"] = "Rulman, motor, redüktör ve sarf malzeme"
        };

        return ProductCategories.All.Select(name => new Category
        {
            Name = name,
            Description = descriptions.TryGetValue(name, out var d) ? d : null,
            CreatedBy = createdBy
        });
    }

    private static IEnumerable<Product> SampleProducts(string createdBy) => new[]
    {
        // --- CNC Tezgahları ---
        new Product { Name = "CNC Dik İşleme Merkezi VMC-850", Description = "3 eksen, 850x500x500 mm çalışma alanı, 12.000 dev/dk", Price = 1_250_000m, StockQuantity = 3, Category = "CNC Tezgahları", CreatedBy = createdBy },
        new Product { Name = "CNC Yatay İşleme Merkezi HMC-630", Description = "Paletli sistem, 630x630 tabla, yüksek tork", Price = 2_150_000m, StockQuantity = 2, Category = "CNC Tezgahları", CreatedBy = createdBy },

        // --- Torna Tezgahları ---
        new Product { Name = "Üniversal Torna Tezgahı TUR-560", Description = "560 mm ayna, 1500 mm punta mesafesi", Price = 420_000m, StockQuantity = 5, Category = "Torna Tezgahları", CreatedBy = createdBy },
        new Product { Name = "CNC Torna Tezgahı SLT-400", Description = "8 istasyonlu taret, 400 mm ayna, canlı takım", Price = 890_000m, StockQuantity = 4, Category = "Torna Tezgahları", CreatedBy = createdBy },

        // --- Freze Tezgahları ---
        new Product { Name = "CNC Freze Tezgahı FRZ-1000", Description = "Otomatik takım değiştirici, Fanuc kontrol", Price = 680_000m, StockQuantity = 2, Category = "Freze Tezgahları", CreatedBy = createdBy },
        new Product { Name = "Üniversal Freze Tezgahı UF-320", Description = "Manuel, dijital eksen göstergesi", Price = 260_000m, StockQuantity = 3, Category = "Freze Tezgahları", CreatedBy = createdBy },

        // --- Kaynak Makineleri ---
        new Product { Name = "MIG/MAG Kaynak Makinesi 400A", Description = "Su soğutmalı, dijital gösterge", Price = 38_500m, StockQuantity = 15, Category = "Kaynak Makineleri", CreatedBy = createdBy },
        new Product { Name = "TIG Kaynak Makinesi 300A AC/DC", Description = "Alüminyum kaynağı için AC/DC, darbe modu", Price = 52_000m, StockQuantity = 10, Category = "Kaynak Makineleri", CreatedBy = createdBy },
        new Product { Name = "Plazma Kesme Makinesi 120A", Description = "40 mm kesme kapasitesi, CNC uyumlu", Price = 74_500m, StockQuantity = 7, Category = "Kaynak Makineleri", CreatedBy = createdBy },

        // --- Hidrolik Sistemler ---
        new Product { Name = "Hidrolik Güç Ünitesi 30 kW", Description = "250 bar, 60 L/dk debi", Price = 95_000m, StockQuantity = 8, Category = "Hidrolik Sistemler", CreatedBy = createdBy },
        new Product { Name = "Hidrolik Pres 100 Ton", Description = "C tipi gövde, PLC kontrollü", Price = 315_000m, StockQuantity = 3, Category = "Hidrolik Sistemler", CreatedBy = createdBy },
        new Product { Name = "Hidrolik Silindir 80x400 mm", Description = "Çift etkili, 250 bar", Price = 12_900m, StockQuantity = 40, Category = "Hidrolik Sistemler", CreatedBy = createdBy },

        // --- Pnömatik Sistemler ---
        new Product { Name = "Pnömatik Silindir ISO 63x200", Description = "Çift etkili, manyetik pistonlu", Price = 3_450m, StockQuantity = 90, Category = "Pnömatik Sistemler", CreatedBy = createdBy },
        new Product { Name = "Şartlandırıcı Ünitesi (FRL) 1/2\"", Description = "Filtre + regülatör + yağlayıcı", Price = 1_250m, StockQuantity = 150, Category = "Pnömatik Sistemler", CreatedBy = createdBy },

        // --- Kompresörler ---
        new Product { Name = "Vidalı Hava Kompresörü 15 HP", Description = "10 bar, 1800 L/dk, sessiz kabin", Price = 145_000m, StockQuantity = 6, Category = "Kompresörler", CreatedBy = createdBy },
        new Product { Name = "Pistonlu Kompresör 5.5 HP 200L", Description = "Çift kademeli, 200 litre tank", Price = 42_000m, StockQuantity = 12, Category = "Kompresörler", CreatedBy = createdBy },

        // --- Jeneratörler ---
        new Product { Name = "Dizel Jeneratör 100 kVA", Description = "Otomatik transfer panolu, kabinli", Price = 480_000m, StockQuantity = 4, Category = "Jeneratörler", CreatedBy = createdBy },
        new Product { Name = "Dizel Jeneratör 250 kVA", Description = "Endüstriyel tesis için, susturuculu", Price = 890_000m, StockQuantity = 2, Category = "Jeneratörler", CreatedBy = createdBy },

        // --- Kesici Takımlar ---
        new Product { Name = "Karbür Freze Çakısı Seti (10 parça)", Description = "TiAlN kaplama, 4-16 mm", Price = 4_750m, StockQuantity = 120, Category = "Kesici Takımlar", CreatedBy = createdBy },
        new Product { Name = "Torna Kalemi Seti (12 parça)", Description = "Değiştirilebilir uçlu, sağ/sol", Price = 6_900m, StockQuantity = 80, Category = "Kesici Takımlar", CreatedBy = createdBy },
        new Product { Name = "HSS Matkap Ucu Seti 1-13 mm", Description = "25 parça, metal kutulu", Price = 2_150m, StockQuantity = 200, Category = "Kesici Takımlar", CreatedBy = createdBy },

        // --- Ölçüm Cihazları ---
        new Product { Name = "Dijital Kumpas 150 mm", Description = "0,01 mm hassasiyet, IP54", Price = 1_450m, StockQuantity = 250, Category = "Ölçüm Cihazları", CreatedBy = createdBy },
        new Product { Name = "Mikrometre Seti 0-100 mm", Description = "4 parça, sertifikalı", Price = 5_600m, StockQuantity = 60, Category = "Ölçüm Cihazları", CreatedBy = createdBy },
        new Product { Name = "Lazer Mesafe Ölçer 100 m", Description = "±1,5 mm hassasiyet, Bluetooth", Price = 3_200m, StockQuantity = 45, Category = "Ölçüm Cihazları", CreatedBy = createdBy },

        // --- Yedek Parça ---
        new Product { Name = "Rulman Seti SKF 6205 (kutu)", Description = "Endüstriyel rulman, 25x52x15 mm", Price = 1_890m, StockQuantity = 0, Category = "Yedek Parça", CreatedBy = createdBy },
        new Product { Name = "Servo Motor 2 kW", Description = "AC servo, enkoderli, fren opsiyonlu", Price = 28_500m, StockQuantity = 18, Category = "Yedek Parça", CreatedBy = createdBy },
        new Product { Name = "Redüktör 1:20 Flanşlı", Description = "Helisel dişli, döküm gövde", Price = 9_750m, StockQuantity = 25, Category = "Yedek Parça", CreatedBy = createdBy },
        new Product { Name = "Endüstriyel Rulman FAG 6308", Description = "40x90x23 mm, yüksek devir", Price = 2_480m, StockQuantity = 0, Category = "Yedek Parça", CreatedBy = createdBy }
    };
}
