# رفع المشروع على Render.com

## المتطلبات
- حساب على [Render.com](https://render.com)
- المشروع محمّل على GitHub/GitLab

## خطوات الرفع

### 1. رفع المشروع على GitHub
```bash
git init
git add .
git commit -m "initial commit"
git remote add origin https://github.com/USERNAME/product-locator.git
git push -u origin main
```

### 2. إنشاء Web Service على Render
1. اذهب إلى [dashboard.render.com](https://dashboard.render.com)
2. اضغط **New → Web Service**
3. اربط repository من GitHub
4. اختر:
   - **Runtime:** Docker
   - **Dockerfile Path:** `./Dockerfile`
   - **Docker Context:** `.` (Root)

### 3. إعداد Persistent Disk (للـ SQLite)
في صفحة الـ Service اذهب إلى **Disks**:
- **Name:** sqlite-data
- **Mount Path:** `/data`
- **Size:** 1 GB

### 4. إعداد Environment Variables
في قسم **Environment**:

| Variable | Value |
|----------|-------|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__DefaultConnection` | `Data Source=/data/productlocator.db` |
| `Jwt__Key` | *(نص عشوائي طويل — 64 حرف)* |
| `Jwt__Issuer` | `ProductLocatorPlatform` |
| `Jwt__Audience` | `ProductLocatorUsers` |
| `App__BaseUrl` | `https://your-app-name.onrender.com` |

### 5. Deploy
اضغط **Deploy** وانتظر اكتمال البناء (~3-5 دقائق).

## ملاحظات مهمة

### SQLite على Render
- الملف يُحفظ في `/data/productlocator.db` على الـ Persistent Disk
- بدون Disk → يُحذف الـ DB عند كل deploy
- الـ Disk متاح في الخطة المدفوعة فقط ($1/شهر)

### بديل مجاني: PostgreSQL
إذا أردت قاعدة بيانات مجانية:
1. أنشئ **PostgreSQL** service على Render (مجاني)
2. غيّر connection string وأضف `Npgsql.EntityFrameworkCore.PostgreSQL` package
3. غيّر `UseSqlite` → `UseNpgsql` في `DependencyInjection.cs`

### الحساب الافتراضي بعد الرفع
```
Email:    admin@productlocator.com
Password: Admin@123456
```
**غيّر كلمة المرور فور تسجيل الدخول!**
