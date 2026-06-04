# Product Locator Platform — Development Guide

## Quick Start

```bash
# Run the application
dotnet run --project src/ProductLocator.Web

# App will be at http://localhost:5090
```

## Default Admin Credentials

- **Email:** admin@productlocator.com
- **Password:** Admin@123456
- **Role:** SuperAdmin

## Admin Panel

Navigate to: `http://localhost:5090/admin`

## Key URLs

| URL | Description |
|-----|-------------|
| `/` | Homepage (Arabic default) |
| `/home/products` | Products listing |
| `/home/productdetail/{id}` | Product detail + map |
| `/admin` | Dashboard |
| `/admin/products` | Product management |
| `/admin/locations` | Location management |
| `/admin/categories` | Category management |
| `/admin/users` | User management (SuperAdmin only) |
| `/admin/settings` | Site settings (SuperAdmin only) |
| `/admin/settings/homepage` | Homepage builder |
| `/admin/media` | Media library |
| `/auth/login` | Login page |
| `/home/setlanguage?lang=en` | Switch to English |
| `/home/setlanguage?lang=ar` | Switch to Arabic |

## Architecture

```
src/
├── ProductLocator.Domain/         # Entities, Enums, Interfaces
├── ProductLocator.Application/    # CQRS queries/commands + DTOs
├── ProductLocator.Infrastructure/ # EF Core, JWT, Storage, Services
└── ProductLocator.Web/            # ASP.NET Core MVC controllers + Views
```

## Database

- SQLite (file: `productlocator.db` in Web project root)
- Migrations in `src/ProductLocator.Infrastructure/Persistence/Migrations/`
- DB is auto-migrated and seeded on startup

```bash
# Add new migration
dotnet ef migrations add <Name> \
  --project src/ProductLocator.Infrastructure \
  --startup-project src/ProductLocator.Web \
  --output-dir Persistence/Migrations
```

## Switching to Cloud Storage

Replace `LocalStorageService` registration in `DependencyInjection.cs`:

```csharp
// Current (local)
services.AddSingleton<IStorageService>(new LocalStorageService(uploadsPath, baseUrl));

// Azure Blob (implement AzureBlobStorageService : IStorageService)
services.AddSingleton<IStorageService, AzureBlobStorageService>();
```

## User Roles

| Role | Products | Locations | Users | Settings |
|------|----------|-----------|-------|----------|
| SuperAdmin | ✅ | ✅ | ✅ | ✅ |
| ContentManager | ✅ | ❌ | ❌ | ❌ |
| SalesManager | ❌ | ✅ | ❌ | ❌ |
| Viewer | Read | Read | ❌ | ❌ |
