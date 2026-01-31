# Production Planning API

API برای مدیریت فرم‌های برنامه عملیاتی تولید با ASP.NET Core 9

## ویژگی‌ها

- ✅ ایجاد، ویرایش، حذف و مشاهده فرم‌های تولید
- ✅ مدیریت برنامه‌ریزی روزانه (7 روز هفته)
- ✅ پایگاه داده SQL Server
- ✅ مستندات کامل Swagger
- ✅ پشتیبانی از CORS

## پیش‌نیازها

- .NET 9 SDK
- SQL Server
- نام کاربری: `sa`
- رمز عبور: `K@veh123*`

## نصب و راه‌اندازی

### 1. بازیابی پکیج‌ها

```bash
dotnet restore
```

### 2. اعمال Migration و ایجاد دیتابیس

```bash
dotnet ef database update
```

### 3. اجرای برنامه

```bash
dotnet run
```

پس از اجرا، API در آدرس زیر در دسترس خواهد بود:

- HTTPS: `https://localhost:5001`
- HTTP: `http://localhost:5000`

### 4. مشاهده مستندات Swagger

مرورگر خود را باز کرده و به آدرس زیر بروید:

```
https://localhost:5001
```

## API Endpoints

### دریافت تمام فرم‌ها

```
GET /api/ProductionForms
```

### دریافت یک فرم خاص

```
GET /api/ProductionForms/{id}
```

### جستجو بر اساس شماره فرم

```
GET /api/ProductionForms/search?formNumber=F0201
```

### ایجاد فرم جدید

```
POST /api/ProductionForms
Content-Type: application/json

{
  "productType": "صنعتی",
  "productName": "نام محصول",
  "productionStartDate": "2024-01-01",
  "productionEndDate": "2024-01-07",
  "productionQuantity": 1000,
  "dailySchedules": [
    {
      "dayNumber": 1,
      "dayName": "شنبه",
      "productionAmount": 150,
      "startTime": "08:00",
      "endTime": "16:00"
    }
  ]
}
```

### بروزرسانی فرم

```
PUT /api/ProductionForms/{id}
Content-Type: application/json

{
  "productType": "صنعتی",
  "productName": "نام محصول بروز شده",
  ...
}
```

### حذف فرم

```
DELETE /api/ProductionForms/{id}
```

## ساختار دیتابیس

### جدول ProductionForms

فیلدهای اصلی:

- Id (کلید اصلی)
- FormNumber (شماره فرم)
- ProductType (نوع محصول: صنعتی/غیر صنعتی)
- ProductName (نام محصول)
- ProductionStartDate (تاریخ شروع تولید)
- ProductionEndDate (تاریخ پایان تولید)
- ProductionQuantity (تعداد تولید)
- MoldCount (تعداد قالب)
- ColorCount (تعداد رنگ)
- PalletCount (تعداد پالتچر)
- و فیلدهای دیگر...

### جدول DailySchedules

فیلدهای اصلی:

- Id (کلید اصلی)
- ProductionFormId (کلید خارجی)
- DayNumber (شماره روز 1-7)
- DayName (نام روز)
- Date (تاریخ)
- ProductionAmount (میزان تولید)
- StartTime (ساعت شروع)
- EndTime (ساعت پایان)
- Notes (یادداشت)

## تنظیمات Connection String

فایل `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ProductionPlanningDb;User Id=sa;Password=K@veh123*;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

## مثال استفاده با cURL

### دریافت تمام فرم‌ها

```bash
curl -X GET "https://localhost:5001/api/ProductionForms" -H "accept: application/json"
```

### ایجاد فرم جدید

```bash
curl -X POST "https://localhost:5001/api/ProductionForms" \
  -H "Content-Type: application/json" \
  -d '{
    "productType": "صنعتی",
    "productName": "محصول نمونه",
    "productionQuantity": 500,
    "dailySchedules": [
      {
        "dayNumber": 1,
        "dayName": "شنبه",
        "productionAmount": 100
      }
    ]
  }'
```

## مثال استفاده با JavaScript (Fetch API)

```javascript
// دریافت تمام فرم‌ها
async function getAllForms() {
  const response = await fetch("https://localhost:5001/api/ProductionForms");
  const forms = await response.json();
  console.log(forms);
}

// ایجاد فرم جدید
async function createForm() {
  const newForm = {
    productType: "صنعتی",
    productName: "محصول تست",
    productionQuantity: 1000,
    dailySchedules: [
      {
        dayNumber: 1,
        dayName: "شنبه",
        productionAmount: 150,
        startTime: "08:00",
        endTime: "16:00",
      },
    ],
  };

  const response = await fetch("https://localhost:5001/api/ProductionForms", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(newForm),
  });

  const result = await response.json();
  console.log(result);
}
```

## توسعه و نگهداری

### اضافه کردن Migration جدید

```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

### حذف آخرین Migration

```bash
dotnet ef migrations remove
```

### بازسازی دیتابیس

```bash
dotnet ef database drop
dotnet ef database update
```

## تکنولوژی‌های استفاده شده

- ASP.NET Core 9
- Entity Framework Core 9
- SQL Server
- Swagger/OpenAPI
- RESTful API

## لایسنس

این پروژه برای استفاده داخلی شرکت طراحی شده است.
