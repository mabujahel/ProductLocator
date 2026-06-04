using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProductLocator.Domain.Entities;
using ProductLocator.Domain.Enums;

namespace ProductLocator.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        await context.Database.MigrateAsync();

        await SeedRolesAsync(roleManager);
        await SeedUsersAsync(userManager);
        await SeedCategoriesAsync(context);
        await SeedBrandsAsync(context);
        await SeedPartnersAsync(context);
        await SeedLocationsAsync(context);
        await SeedProductsAsync(context);
        await SeedProductLocationsAsync(context);
    }

    // ─── Roles ───────────────────────────────────────────────────────────────
    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = ["SuperAdmin", "ContentManager", "SalesManager", "Viewer"];
        foreach (var role in roles)
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
    }

    // ─── Users ───────────────────────────────────────────────────────────────
    private static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager)
    {
        var users = new[]
        {
            new { Email = "admin@productlocator.com",   NameAr = "مدير النظام",        NameEn = "System Administrator", Role = UserRole.SuperAdmin,       RoleName = "SuperAdmin"       , Pass = "Admin@123456"   },
            new { Email = "content@productlocator.com", NameAr = "مدير المحتوى",       NameEn = "Content Manager",      Role = UserRole.ContentManager,   RoleName = "ContentManager"   , Pass = "Content@123456" },
            new { Email = "sales@productlocator.com",   NameAr = "مدير التوزيع",       NameEn = "Sales Manager",        Role = UserRole.SalesManager,     RoleName = "SalesManager"     , Pass = "Sales@123456"   },
            new { Email = "viewer@productlocator.com",  NameAr = "محلل البيانات",      NameEn = "Data Analyst",         Role = UserRole.Viewer,           RoleName = "Viewer"           , Pass = "Viewer@123456"  },
        };

        foreach (var u in users)
        {
            if (await userManager.FindByEmailAsync(u.Email) is not null) continue;
            var user = new ApplicationUser
            {
                UserName = u.Email, Email = u.Email,
                FullNameAr = u.NameAr, FullNameEn = u.NameEn,
                Role = u.Role, IsActive = true, EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(user, u.Pass);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(user, u.RoleName);
        }
    }

    // ─── Categories ──────────────────────────────────────────────────────────
    private static async Task SeedCategoriesAsync(AppDbContext db)
    {
        if (await db.Categories.AnyAsync()) return;

        db.Categories.AddRange(
            new Category { NameAr = "أغذية ومواد غذائية",   NameEn = "Food & Groceries",     DescriptionAr = "جميع المنتجات الغذائية والبقالة",          DescriptionEn = "All food and grocery products",               SortOrder = 1 },
            new Category { NameAr = "مشروبات",               NameEn = "Beverages",             DescriptionAr = "عصائر، مياه، مشروبات ساخنة وباردة",        DescriptionEn = "Juices, water, hot and cold drinks",          SortOrder = 2 },
            new Category { NameAr = "منتجات الألبان",         NameEn = "Dairy Products",        DescriptionAr = "حليب، جبن، زبادي ومشتقات الألبان",         DescriptionEn = "Milk, cheese, yogurt and dairy derivatives",  SortOrder = 3 },
            new Category { NameAr = "المخابز والحلويات",      NameEn = "Bakery & Sweets",       DescriptionAr = "خبز، كيك، بسكويت وحلويات متنوعة",          DescriptionEn = "Bread, cakes, biscuits and sweets",           SortOrder = 4 },
            new Category { NameAr = "منظفات ومستلزمات منزلية", NameEn = "Household & Cleaning", DescriptionAr = "منظفات، معقمات ومستلزمات المنزل",           DescriptionEn = "Detergents, sanitizers and home supplies",    SortOrder = 5 },
            new Category { NameAr = "العناية الشخصية",         NameEn = "Personal Care",         DescriptionAr = "منتجات العناية بالبشرة والشعر والجسم",     DescriptionEn = "Skin, hair and body care products",           SortOrder = 6 },
            new Category { NameAr = "الصحة والعافية",          NameEn = "Health & Wellness",     DescriptionAr = "فيتامينات، مكملات غذائية ومنتجات صحية",    DescriptionEn = "Vitamins, supplements and health products",   SortOrder = 7 },
            new Category { NameAr = "رعاية الأطفال",           NameEn = "Baby Care",             DescriptionAr = "حفاضات، أغذية أطفال ومستلزمات الرضع",     DescriptionEn = "Diapers, baby food and infant supplies",      SortOrder = 8 }
        );
        await db.SaveChangesAsync();
    }

    // ─── Brands ──────────────────────────────────────────────────────────────
    private static async Task SeedBrandsAsync(AppDbContext db)
    {
        if (await db.Brands.AnyAsync()) return;

        db.Brands.AddRange(
            new Brand { NameAr = "النخلة الذهبية",  NameEn = "Golden Palm"   },
            new Brand { NameAr = "الربيع",           NameEn = "Al Rabee"      },
            new Brand { NameAr = "نجمة",             NameEn = "Najma"         },
            new Brand { NameAr = "البستان",          NameEn = "Al Bustan"     },
            new Brand { NameAr = "الطازج",           NameEn = "Al Tazij"      },
            new Brand { NameAr = "صافي",             NameEn = "Safi"          },
            new Brand { NameAr = "الشفاء",           NameEn = "Al Shifa"      },
            new Brand { NameAr = "درة",              NameEn = "Dorra"         }
        );
        await db.SaveChangesAsync();
    }

    // ─── Partners ────────────────────────────────────────────────────────────
    private static async Task SeedPartnersAsync(AppDbContext db)
    {
        if (await db.Partners.AnyAsync()) return;

        db.Partners.AddRange(
            new Partner { NameAr = "مجموعة بن داود",       NameEn = "Bin Dawood Group",     SortOrder = 1 },
            new Partner { NameAr = "شركة التوزيع الوطنية", NameEn = "National Distribution", SortOrder = 2 },
            new Partner { NameAr = "سلسلة هايبر بنده",    NameEn = "Hyper Panda",           SortOrder = 3 },
            new Partner { NameAr = "كارفور السعودية",      NameEn = "Carrefour KSA",         SortOrder = 4 },
            new Partner { NameAr = "لولو هايبرماركت",     NameEn = "Lulu Hypermarket",      SortOrder = 5 },
            new Partner { NameAr = "أسواق المزرعة",       NameEn = "Al Mazraa Markets",     SortOrder = 6 }
        );
        await db.SaveChangesAsync();
    }

    // ─── Locations ───────────────────────────────────────────────────────────
    private static async Task SeedLocationsAsync(AppDbContext db)
    {
        if (await db.Locations.AnyAsync()) return;

        db.Locations.AddRange(
            // الرياض
            new Location { NameAr = "هايبر بنده - العليا",         NameEn = "Hyper Panda - Olaya",           AddressAr = "طريق الملك فهد، حي العليا",    City = "الرياض",   Region = "منطقة الرياض",   Latitude = 24.6877, Longitude = 46.6845, Phone = "011-2010000", WorkingHours = "8ص - 12م",  LocationType = "متجر"    },
            new Location { NameAr = "كارفور - مول العرب",           NameEn = "Carrefour - Mall of Arabia",    AddressAr = "طريق الملك عبدالعزيز، النسيم", City = "الرياض",   Region = "منطقة الرياض",   Latitude = 24.7136, Longitude = 46.6753, Phone = "011-2020000", WorkingHours = "9ص - 12م",  LocationType = "متجر"    },
            new Location { NameAr = "لولو - طريق الدائري الشمالي", NameEn = "Lulu - North Ring Road",        AddressAr = "الطريق الدائري الشمالي",       City = "الرياض",   Region = "منطقة الرياض",   Latitude = 24.7541, Longitude = 46.6200, Phone = "011-2030000", WorkingHours = "8ص - 12م",  LocationType = "متجر"    },
            new Location { NameAr = "موزع المنطقة الوسطى",          NameEn = "Central Region Distributor",   AddressAr = "المنطقة الصناعية، الرياض",     City = "الرياض",   Region = "منطقة الرياض",   Latitude = 24.6300, Longitude = 46.7100, Phone = "011-3000000", WorkingHours = "7ص - 4م",   LocationType = "موزع"    },
            new Location { NameAr = "فرع المعذر",                   NameEn = "Al Mudhaar Branch",             AddressAr = "حي المعذر، الرياض",            City = "الرياض",   Region = "منطقة الرياض",   Latitude = 24.6500, Longitude = 46.7300, Phone = "011-4000000", WorkingHours = "8ص - 10م",  LocationType = "فرع"     },
            // جدة
            new Location { NameAr = "هايبر بنده - جدة",            NameEn = "Hyper Panda - Jeddah",          AddressAr = "طريق الملك عبدالله، الروضة",   City = "جدة",      Region = "منطقة مكة المكرمة", Latitude = 21.5433, Longitude = 39.1728, Phone = "012-1010000", WorkingHours = "9ص - 1ص",   LocationType = "متجر"    },
            new Location { NameAr = "كارفور - بلازا جدة",           NameEn = "Carrefour - Jeddah Plaza",      AddressAr = "طريق الأمير محمد بن عبدالعزيز", City = "جدة",     Region = "منطقة مكة المكرمة", Latitude = 21.5600, Longitude = 39.1500, Phone = "012-2020000", WorkingHours = "9ص - 12م",  LocationType = "متجر"    },
            new Location { NameAr = "موزع المنطقة الغربية",         NameEn = "Western Region Distributor",    AddressAr = "المنطقة الصناعية، جدة",        City = "جدة",      Region = "منطقة مكة المكرمة", Latitude = 21.4800, Longitude = 39.2200, Phone = "012-3000000", WorkingHours = "7ص - 4م",   LocationType = "موزع"    },
            // الدمام
            new Location { NameAr = "لولو - الدمام",                NameEn = "Lulu - Dammam",                 AddressAr = "طريق الأمير محمد بن فهد",      City = "الدمام",   Region = "المنطقة الشرقية", Latitude = 26.4207, Longitude = 50.0888, Phone = "013-1010000", WorkingHours = "9ص - 12م",  LocationType = "متجر"    },
            new Location { NameAr = "موزع المنطقة الشرقية",         NameEn = "Eastern Region Distributor",    AddressAr = "المنطقة الصناعية الأولى، الدمام", City = "الدمام", Region = "المنطقة الشرقية", Latitude = 26.3900, Longitude = 50.1000, Phone = "013-2000000", WorkingHours = "7ص - 4م",   LocationType = "موزع"    },
            // مكة المكرمة
            new Location { NameAr = "أسواق العزيزية - مكة",         NameEn = "Aziziyah Markets - Makkah",     AddressAr = "حي العزيزية، مكة المكرمة",     City = "مكة المكرمة", Region = "منطقة مكة المكرمة", Latitude = 21.3891, Longitude = 39.8579, Phone = "012-5000000", WorkingHours = "8ص - 12م", LocationType = "متجر"    },
            // المدينة المنورة
            new Location { NameAr = "سوبرماركت النور - المدينة",    NameEn = "Al Noor Supermarket - Madinah", AddressAr = "طريق الملك عبدالعزيز، المدينة", City = "المدينة المنورة", Region = "منطقة المدينة المنورة", Latitude = 24.5247, Longitude = 39.5692, Phone = "014-1000000", WorkingHours = "8ص - 11م", LocationType = "متجر" }
        );
        await db.SaveChangesAsync();
    }

    // ─── Products ────────────────────────────────────────────────────────────
    private static async Task SeedProductsAsync(AppDbContext db)
    {
        if (await db.Products.AnyAsync()) return;

        var cats  = await db.Categories.ToDictionaryAsync(c => c.NameAr, c => c.Id);
        var brands = await db.Brands.ToDictionaryAsync(b => b.NameAr, b => b.Id);

        var now = DateTime.UtcNow;

        const string imgBase = "/images/products";

        var products = new List<Product>
        {
            // ── أغذية ──────────────────────────────────────────
            new Product
            {
                NameAr = "أرز بسمتي ممتاز",
                NameEn = "Premium Basmati Rice",
                MainImageUrl = $"{imgBase}/prd-001.svg",
                DescriptionAr = "أرز بسمتي طويل الحبة ذو جودة عالية، يتميز برائحته العطرية وطعمه اللذيذ. مناسب لجميع أنواع المأكولات العربية والشرقية.",
                DescriptionEn = "Premium long-grain basmati rice with aromatic fragrance and delicious taste. Suitable for all types of Arabic and Eastern cuisine.",
                Code = "PRD-001", CategoryId = cats["أغذية ومواد غذائية"], BrandId = brands["النخلة الذهبية"],
                Status = AvailabilityStatus.Available, IsFeatured = true,
                Slug = "premium-basmati-rice-001",
                MetaTitleAr = "أرز بسمتي ممتاز - النخلة الذهبية", MetaTitleEn = "Premium Basmati Rice - Golden Palm",
                MetaDescriptionAr = "اشترِ أفضل أرز بسمتي في المملكة", MetaDescriptionEn = "Buy the best basmati rice in Saudi Arabia",
                CreatedAt = now.AddDays(-30), UpdatedAt = now.AddDays(-5)
            },
            new Product
            {
                NameAr = "زيت زيتون بكر ممتاز",
                NameEn = "Extra Virgin Olive Oil",
                DescriptionAr = "زيت زيتون بكر ممتاز مستخرج بالضغط البارد، غني بمضادات الأكسدة والأحماض الدهنية الأحادية غير المشبعة.",
                DescriptionEn = "Extra virgin olive oil cold-pressed, rich in antioxidants and monounsaturated fatty acids.",
                Code = "PRD-002", CategoryId = cats["أغذية ومواد غذائية"], BrandId = brands["البستان"],
                Status = AvailabilityStatus.Available, IsFeatured = true,
                Slug = "extra-virgin-olive-oil-002",
                CreatedAt = now.AddDays(-28), UpdatedAt = now.AddDays(-3)
            },
            new Product
            {
                NameAr = "معكرونة سباغيتي",
                NameEn = "Spaghetti Pasta",
                DescriptionAr = "معكرونة سباغيتي مصنوعة من القمح الصلب، سريعة الطهي ولذيذة الطعم.",
                DescriptionEn = "Spaghetti pasta made from durum wheat, quick to cook and delicious.",
                Code = "PRD-003", CategoryId = cats["أغذية ومواد غذائية"], BrandId = brands["الربيع"],
                Status = AvailabilityStatus.Available, IsFeatured = false,
                Slug = "spaghetti-pasta-003",
                CreatedAt = now.AddDays(-25), UpdatedAt = now.AddDays(-2)
            },
            new Product
            {
                NameAr = "عسل طبيعي أصيل",
                NameEn = "Natural Pure Honey",
                DescriptionAr = "عسل طبيعي 100% مستخلص من أجود أنواع الأزهار، غني بالفيتامينات والمعادن.",
                DescriptionEn = "100% natural honey extracted from the finest flowers, rich in vitamins and minerals.",
                Code = "PRD-004", CategoryId = cats["أغذية ومواد غذائية"], BrandId = brands["الشفاء"],
                Status = AvailabilityStatus.Available, IsFeatured = true,
                Slug = "natural-pure-honey-004",
                CreatedAt = now.AddDays(-22), UpdatedAt = now.AddDays(-1)
            },
            new Product
            {
                NameAr = "دقيق القمح متعدد الأغراض",
                NameEn = "All-Purpose Wheat Flour",
                DescriptionAr = "دقيق قمح عالي الجودة مناسب للخبز والمعجنات وجميع أنواع الحلويات.",
                DescriptionEn = "High-quality wheat flour suitable for baking, pastries and all kinds of sweets.",
                Code = "PRD-005", CategoryId = cats["أغذية ومواد غذائية"], BrandId = brands["النخلة الذهبية"],
                Status = AvailabilityStatus.Available, IsFeatured = false,
                Slug = "all-purpose-wheat-flour-005",
                CreatedAt = now.AddDays(-20), UpdatedAt = now.AddDays(-1)
            },
            // ── مشروبات ────────────────────────────────────────
            new Product
            {
                NameAr = "مياه معدنية طبيعية",
                NameEn = "Natural Mineral Water",
                DescriptionAr = "مياه معدنية طبيعية نقية مستخرجة من ينابيع جبلية، غنية بالمعادن الضرورية للجسم.",
                DescriptionEn = "Pure natural mineral water extracted from mountain springs, rich in minerals essential for the body.",
                Code = "PRD-006", CategoryId = cats["مشروبات"], BrandId = brands["صافي"],
                Status = AvailabilityStatus.Available, IsFeatured = true,
                Slug = "natural-mineral-water-006",
                CreatedAt = now.AddDays(-18), UpdatedAt = now
            },
            new Product
            {
                NameAr = "عصير برتقال طازج",
                NameEn = "Fresh Orange Juice",
                DescriptionAr = "عصير برتقال طازج 100% بدون إضافات أو مواد حافظة، غني بفيتامين C.",
                DescriptionEn = "100% fresh orange juice with no additives or preservatives, rich in vitamin C.",
                Code = "PRD-007", CategoryId = cats["مشروبات"], BrandId = brands["الطازج"],
                Status = AvailabilityStatus.Available, IsFeatured = true,
                Slug = "fresh-orange-juice-007",
                CreatedAt = now.AddDays(-15), UpdatedAt = now
            },
            new Product
            {
                NameAr = "شاي أحمر أكياس",
                NameEn = "Red Tea Bags",
                DescriptionAr = "شاي أحمر فاخر في أكياس مريحة للاستخدام، ذو نكهة قوية وعطر رائع.",
                DescriptionEn = "Premium red tea in convenient bags, with strong flavor and wonderful aroma.",
                Code = "PRD-008", CategoryId = cats["مشروبات"], BrandId = brands["نجمة"],
                Status = AvailabilityStatus.Available, IsFeatured = false,
                Slug = "red-tea-bags-008",
                CreatedAt = now.AddDays(-12), UpdatedAt = now
            },
            // ── منتجات الألبان ──────────────────────────────────
            new Product
            {
                NameAr = "حليب طازج كامل الدسم",
                NameEn = "Full Fat Fresh Milk",
                DescriptionAr = "حليب طازج كامل الدسم مبستر ومعقم، غني بالبروتين والكالسيوم وفيتامين D.",
                DescriptionEn = "Full-fat pasteurized and sterilized fresh milk, rich in protein, calcium and vitamin D.",
                Code = "PRD-009", CategoryId = cats["منتجات الألبان"], BrandId = brands["الربيع"],
                Status = AvailabilityStatus.Available, IsFeatured = true,
                Slug = "full-fat-fresh-milk-009",
                CreatedAt = now.AddDays(-10), UpdatedAt = now
            },
            new Product
            {
                NameAr = "جبنة بيضاء طازجة",
                NameEn = "Fresh White Cheese",
                DescriptionAr = "جبنة بيضاء طازجة مصنوعة من أجود أنواع الحليب، مثالية للفطور والسلطات.",
                DescriptionEn = "Fresh white cheese made from the finest milk, ideal for breakfast and salads.",
                Code = "PRD-010", CategoryId = cats["منتجات الألبان"], BrandId = brands["نجمة"],
                Status = AvailabilityStatus.Available, IsFeatured = false,
                Slug = "fresh-white-cheese-010",
                CreatedAt = now.AddDays(-8), UpdatedAt = now
            },
            new Product
            {
                NameAr = "زبادي يوناني",
                NameEn = "Greek Yogurt",
                DescriptionAr = "زبادي يوناني كريمي كثيف غني بالبروبيوتيك والبروتين، مثالي للوجبات الصحية.",
                DescriptionEn = "Creamy thick Greek yogurt rich in probiotics and protein, ideal for healthy meals.",
                Code = "PRD-011", CategoryId = cats["منتجات الألبان"], BrandId = brands["الربيع"],
                Status = AvailabilityStatus.Available, IsFeatured = true,
                Slug = "greek-yogurt-011",
                CreatedAt = now.AddDays(-7), UpdatedAt = now
            },
            // ── منظفات ──────────────────────────────────────────
            new Product
            {
                NameAr = "مسحوق غسيل فائق النظافة",
                NameEn = "Ultra Clean Washing Powder",
                DescriptionAr = "مسحوق غسيل قوي يزيل أصعب البقع ويمنح الملابس نظافة ونضارة تدوم طويلاً.",
                DescriptionEn = "Powerful washing powder that removes the toughest stains and gives clothes long-lasting cleanliness.",
                Code = "PRD-012", CategoryId = cats["منظفات ومستلزمات منزلية"], BrandId = brands["درة"],
                Status = AvailabilityStatus.Available, IsFeatured = false,
                Slug = "ultra-clean-washing-powder-012",
                CreatedAt = now.AddDays(-6), UpdatedAt = now
            },
            new Product
            {
                NameAr = "سائل جلي الصحون",
                NameEn = "Dish Washing Liquid",
                DescriptionAr = "سائل جلي الصحون برائحة الليمون، يزيل الدهون بسرعة ويترك الأواني لامعة.",
                DescriptionEn = "Lemon-scented dishwashing liquid that removes grease quickly and leaves dishes shiny.",
                Code = "PRD-013", CategoryId = cats["منظفات ومستلزمات منزلية"], BrandId = brands["درة"],
                Status = AvailabilityStatus.Available, IsFeatured = false,
                Slug = "dish-washing-liquid-013",
                CreatedAt = now.AddDays(-5), UpdatedAt = now
            },
            // ── عناية شخصية ─────────────────────────────────────
            new Product
            {
                NameAr = "شامبو للشعر الجاف",
                NameEn = "Shampoo for Dry Hair",
                DescriptionAr = "شامبو مرطب مصنوع من مستخلصات طبيعية، يغذي الشعر الجاف ويمنحه لمعاناً وحيوية.",
                DescriptionEn = "Moisturizing shampoo made from natural extracts, nourishes dry hair and gives it shine and vitality.",
                Code = "PRD-014", CategoryId = cats["العناية الشخصية"], BrandId = brands["نجمة"],
                Status = AvailabilityStatus.Available, IsFeatured = true,
                Slug = "shampoo-dry-hair-014",
                CreatedAt = now.AddDays(-4), UpdatedAt = now
            },
            new Product
            {
                NameAr = "كريم مرطب للبشرة",
                NameEn = "Skin Moisturizing Cream",
                DescriptionAr = "كريم مرطب يومي للبشرة يحتوي على فيتامين E وزبدة الشيا، يمنح البشرة نعومة تدوم 24 ساعة.",
                DescriptionEn = "Daily skin moisturizer with vitamin E and shea butter, gives skin 24-hour lasting softness.",
                Code = "PRD-015", CategoryId = cats["العناية الشخصية"], BrandId = brands["الشفاء"],
                Status = AvailabilityStatus.Available, IsFeatured = true,
                Slug = "skin-moisturizing-cream-015",
                CreatedAt = now.AddDays(-3), UpdatedAt = now
            },
            // ── صحة وعافية ──────────────────────────────────────
            new Product
            {
                NameAr = "فيتامين C مضاعف",
                NameEn = "Double Vitamin C",
                DescriptionAr = "مكمل غذائي يحتوي على 1000 مجم من فيتامين C لتعزيز المناعة والوقاية من الأمراض.",
                DescriptionEn = "Dietary supplement containing 1000mg of vitamin C to boost immunity and prevent diseases.",
                Code = "PRD-016", CategoryId = cats["الصحة والعافية"], BrandId = brands["الشفاء"],
                Status = AvailabilityStatus.Available, IsFeatured = false,
                Slug = "double-vitamin-c-016",
                CreatedAt = now.AddDays(-2), UpdatedAt = now
            },
            // ── رعاية أطفال ──────────────────────────────────────
            new Product
            {
                NameAr = "حفاضات ناعمة للرضع",
                NameEn = "Soft Baby Diapers",
                DescriptionAr = "حفاضات فائقة النعومة مصنوعة من مواد لا تسبب الحساسية، توفر حماية تصل إلى 12 ساعة.",
                DescriptionEn = "Ultra-soft diapers made from hypoallergenic materials, providing up to 12 hours of protection.",
                Code = "PRD-017", CategoryId = cats["رعاية الأطفال"], BrandId = brands["نجمة"],
                Status = AvailabilityStatus.Available, IsFeatured = true,
                Slug = "soft-baby-diapers-017",
                CreatedAt = now.AddDays(-1), UpdatedAt = now
            },
            new Product
            {
                NameAr = "حليب أطفال مرحلة أولى",
                NameEn = "Stage 1 Baby Formula",
                DescriptionAr = "حليب صناعي للرضع من الميلاد حتى 6 أشهر، غني بالفيتامينات والمعادن الضرورية للنمو.",
                DescriptionEn = "Infant formula from birth to 6 months, rich in vitamins and minerals essential for growth.",
                Code = "PRD-018", CategoryId = cats["رعاية الأطفال"], BrandId = brands["الربيع"],
                Status = AvailabilityStatus.ComingSoon, IsFeatured = false,
                Slug = "stage1-baby-formula-018",
                CreatedAt = now, UpdatedAt = now
            },
        };

        db.Products.AddRange(products);
        await db.SaveChangesAsync();

        // Assign images by Code after saving (IDs are now known)
        var imageMap = new Dictionary<string, string>
        {
            ["PRD-001"] = "/images/products/prd-001.svg",
            ["PRD-002"] = "/images/products/prd-002.svg",
            ["PRD-003"] = "/images/products/prd-003.svg",
            ["PRD-004"] = "/images/products/prd-004.svg",
            ["PRD-005"] = "/images/products/prd-005.svg",
            ["PRD-006"] = "/images/products/prd-006.svg",
            ["PRD-007"] = "/images/products/prd-007.svg",
            ["PRD-008"] = "/images/products/prd-008.svg",
            ["PRD-009"] = "/images/products/prd-009.svg",
            ["PRD-010"] = "/images/products/prd-010.svg",
            ["PRD-011"] = "/images/products/prd-011.svg",
            ["PRD-012"] = "/images/products/prd-012.svg",
            ["PRD-013"] = "/images/products/prd-013.svg",
            ["PRD-014"] = "/images/products/prd-014.svg",
            ["PRD-015"] = "/images/products/prd-015.svg",
            ["PRD-016"] = "/images/products/prd-016.svg",
            ["PRD-017"] = "/images/products/prd-017.svg",
            ["PRD-018"] = "/images/products/prd-018.svg",
        };
        foreach (var p in products.Where(p => p.Code != null && imageMap.ContainsKey(p.Code!)))
        {
            p.MainImageUrl = imageMap[p.Code!];
        }
        await db.SaveChangesAsync();
    }

    // ─── Product ↔ Location ───────────────────────────────────────────────────
    private static async Task SeedProductLocationsAsync(AppDbContext db)
    {
        if (await db.ProductLocations.AnyAsync()) return;

        var products  = await db.Products.ToListAsync();
        var locations = await db.Locations.ToListAsync();

        if (!products.Any() || !locations.Any()) return;

        var rnd = new Random(42);
        var pl  = new List<ProductLocation>();

        foreach (var product in products)
        {
            // كل منتج يتوفر في 3-7 مواقع عشوائية
            var count   = rnd.Next(3, Math.Min(8, locations.Count + 1));
            var picked  = locations.OrderBy(_ => rnd.Next()).Take(count).ToList();

            foreach (var loc in picked)
            {
                // تجنب التكرار
                if (pl.Any(x => x.ProductId == product.Id && x.LocationId == loc.Id)) continue;

                var status = rnd.Next(10) < 8
                    ? AvailabilityStatus.Available
                    : AvailabilityStatus.OutOfStock;

                pl.Add(new ProductLocation
                {
                    ProductId  = product.Id,
                    LocationId = loc.Id,
                    StockStatus = status,
                    AssignedAt  = DateTime.UtcNow.AddDays(-rnd.Next(1, 30))
                });
            }
        }

        db.ProductLocations.AddRange(pl);
        await db.SaveChangesAsync();
    }
}
