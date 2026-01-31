# راهنمای احراز هویت - Production Planning API

## نحوه استفاده از API با JWT Token

این API از سیستم احراز هویت JWT استفاده می‌کند که با **JarApi** یکپارچه شده است.

## مراحل استفاده:

### 1. دریافت Token از JarApi

ابتدا باید از طریق JarApi لاگین کنید و Token دریافت کنید:

**Endpoint:** `POST http://localhost:5000/api/Auth/login`

**Request Body:**

```json
{
  "personnelCode": "کد پرسنلی",
  "password": "رمز عبور"
}
```

**Response:**

```json
{
  "success": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "message": "ورود با موفقیت انجام شد",
  "userInfo": {
    "personnelCode": "1001",
    "firstName": "علی",
    "lastName": "احمدی"
  }
}
```

### 2. استفاده از Token در Production Planning API

پس از دریافت Token، باید آن را در Header تمام درخواست‌های Production Planning API ارسال کنید:

**Header:**

```
Authorization: Bearer YOUR_TOKEN_HERE
```

## مثال‌های استفاده

### استفاده با cURL

```bash
# دریافت لیست فرم‌ها
curl -X GET "https://localhost:5001/api/ProductionForms" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."

# ایجاد فرم جدید
curl -X POST "https://localhost:5001/api/ProductionForms" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." \
  -H "Content-Type: application/json" \
  -d '{
    "productType": "صنعتی",
    "productName": "محصول نمونه"
  }'
```

### استفاده با JavaScript/Fetch

```javascript
// ذخیره Token بعد از لاگین
const token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...";
localStorage.setItem("authToken", token);

// استفاده از Token در درخواست‌ها
async function getProductionForms() {
  const token = localStorage.getItem("authToken");

  const response = await fetch("https://localhost:5001/api/ProductionForms", {
    method: "GET",
    headers: {
      Authorization: `Bearer ${token}`,
      "Content-Type": "application/json",
    },
  });

  if (response.status === 401) {
    console.error("توکن منقضی شده یا نامعتبر است");
    // ریدایرکت به صفحه لاگین
    return;
  }

  const data = await response.json();
  return data;
}

// ایجاد فرم جدید
async function createForm(formData) {
  const token = localStorage.getItem("authToken");

  const response = await fetch("https://localhost:5001/api/ProductionForms", {
    method: "POST",
    headers: {
      Authorization: `Bearer ${token}`,
      "Content-Type": "application/json",
    },
    body: JSON.stringify(formData),
  });

  return await response.json();
}
```

### استفاده با Axios

```javascript
import axios from "axios";

// ایجاد instance با توکن
const api = axios.create({
  baseURL: "https://localhost:5001/api",
  headers: {
    "Content-Type": "application/json",
  },
});

// اضافه کردن توکن به تمام درخواست‌ها
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem("authToken");
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

// مدیریت خطای 401 (Unauthorized)
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      // حذف توکن و ریدایرکت به لاگین
      localStorage.removeItem("authToken");
      window.location.href = "/login";
    }
    return Promise.reject(error);
  }
);

// استفاده
const forms = await api.get("/ProductionForms");
const newForm = await api.post("/ProductionForms", formData);
```

## تست در Swagger UI

1. مرورگر را باز کنید و به آدرس API بروید:

   ```
   https://localhost:5001
   ```

2. روی دکمه **Authorize** (قفل سبز) کلیک کنید

3. Token دریافت شده از JarApi را به این فرمت وارد کنید:
   ```
   Bearer YOUR_TOKEN_HERE
   ```
4. روی **Authorize** کلیک کنید

5. حالا می‌توانید تمام Endpoint ها را تست کنید

## کدهای خطای احراز هویت

| کد               | توضیح                           | راه حل                         |
| ---------------- | ------------------------------- | ------------------------------ |
| 401 Unauthorized | Token ارسال نشده یا نامعتبر است | لاگین مجدد و دریافت Token جدید |
| 403 Forbidden    | دسترسی به این عملیات ندارید     | بررسی نقش کاربری               |

## تنظیمات JWT

این تنظیمات باید در **هر دو API** یکسان باشد:

**appsettings.json:**

```json
{
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyForJwtTokenGenerationMinimum32Characters!",
    "Issuer": "JarApi",
    "Audience": "JarApiClients",
    "ExpiryMinutes": 60
  }
}
```

## نکات امنیتی

1. **هرگز Token را در URL قرار ندهید**
2. **Token را فقط در Header ارسال کنید**
3. **از HTTPS استفاده کنید**
4. **Token را در localStorage یا sessionStorage ذخیره کنید**
5. **Token منقضی شده را پاک کنید و لاگین مجدد بخواهید**
6. **SecretKey را در production تغییر دهید و در محیط امن نگهداری کنید**

## گردش کار کامل (Workflow)

```
┌─────────────┐
│   کاربر      │
└──────┬──────┘
       │
       │ 1. Login Request (PersonnelCode + Password)
       ▼
┌─────────────┐
│   JarApi    │
│   (Auth)    │
└──────┬──────┘
       │
       │ 2. JWT Token
       ▼
┌─────────────┐
│  کاربر      │ ← ذخیره Token
└──────┬──────┘
       │
       │ 3. Request + Token in Header
       ▼
┌─────────────┐
│ Production  │
│ Planning    │ ← بررسی و اعتبارسنجی Token
│   API       │
└──────┬──────┘
       │
       │ 4. Response (Data)
       ▼
┌─────────────┐
│   کاربر     │
└─────────────┘
```

## خطایابی (Troubleshooting)

### مشکل: 401 Unauthorized

**علل احتمالی:**

- Token ارسال نشده است
- فرمت Header اشتباه است (باید `Bearer TOKEN` باشد)
- Token منقضی شده است
- SecretKey یا Issuer/Audience در دو API متفاوت است

**راه حل:**

1. بررسی کنید Token در Header ارسال شده باشد
2. فرمت صحیح: `Authorization: Bearer YOUR_TOKEN`
3. Token جدید دریافت کنید
4. تنظیمات JWT در هر دو API را مقایسه کنید

### مشکل: CORS Error

**راه حل:**
اطمینان حاصل کنید که آدرس فرانت‌اند در تنظیمات CORS اضافه شده باشد.

## API Endpoints (نیازمند Token)

تمام Endpoint های زیر نیاز به Token دارند:

- ✅ `GET /api/ProductionForms` - دریافت لیست فرم‌ها
- ✅ `GET /api/ProductionForms/{id}` - دریافت یک فرم
- ✅ `GET /api/ProductionForms/search` - جستجو
- ✅ `POST /api/ProductionForms` - ایجاد فرم
- ✅ `PUT /api/ProductionForms/{id}` - ویرایش فرم
- ✅ `DELETE /api/ProductionForms/{id}` - حذف فرم
