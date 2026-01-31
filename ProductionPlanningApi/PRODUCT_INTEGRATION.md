# یکپارچه‌سازی با Product Warehouse API

این سند نحوه استفاده از اطلاعات محصولات از Product Warehouse API در Production Planning API را شرح می‌دهد.

## معماری یکپارچه‌سازی

```
┌─────────────────┐         ┌──────────────────┐         ┌─────────────────┐
│   کاربر         │         │  Production      │         │  Product        │
│   (با Token)    │────────▶│  Planning API    │────────▶│  Warehouse API  │
└─────────────────┘         └──────────────────┘         └─────────────────┘
                                     │                             │
                                     │                             │
                                     ▼                             ▼
                            ┌──────────────────┐         ┌─────────────────┐
                            │ ProductionPlan   │         │ ProductWarehouse│
                            │ Database         │         │ Database        │
                            └──────────────────┘         └─────────────────┘
```

## Endpoints اضافه شده

### 1. دریافت لیست محصولات

```http
GET /api/Products
```

**Query Parameters:**

- `search` (optional): جستجو بر اساس کد یا نام محصول
- `page` (optional): شماره صفحه (پیش‌فرض: 1)
- `pageSize` (optional): تعداد در صفحه (پیش‌فرض: 10)

**Headers:**

```
Authorization: Bearer YOUR_TOKEN
```

**Response:**

```json
{
  "products": [
    {
      "id": 1,
      "productCode": "20B1W",
      "productName": "بطری 1 لیتری سفید",
      "market": "ایران",
      "customer": "مشتری نمونه",
      "brimfulCapacity": 1000,
      "weight": 45.5,
      "diameter": 85.2,
      "height": 245.0,
      "color": "سفید",
      "finish": "براق",
      "numberOfBottlesInPallet": 720,
      "numberOfLayers": 6,
      "bottlesPerLayer": 120,
      "palletTotalWeight": 42.5,
      "currentInventory": 1500
    }
  ],
  "totalCount": 25,
  "page": 1,
  "pageSize": 10
}
```

### 2. دریافت یک محصول با شناسه

```http
GET /api/Products/{id}
```

**Example:**

```bash
curl -X GET "https://localhost:5001/api/Products/1" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### 3. دریافت محصول با کد محصول

```http
GET /api/Products/by-code/{productCode}
```

**Example:**

```bash
curl -X GET "https://localhost:5001/api/Products/by-code/20B1W" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

## استفاده در فرم تولید

هنگام ایجاد فرم تولید، می‌توانید اطلاعات محصول را از Product Warehouse بگیرید:

### روش 1: استفاده از شناسه محصول

```json
POST /api/ProductionForms
{
  "productId": 1,
  "productType": "صنعتی",
  "productionQuantity": 5000,
  "dailySchedules": [...]
}
```

### روش 2: استفاده از کد محصول

```json
POST /api/ProductionForms
{
  "productCode": "20B1W",
  "productType": "صنعتی",
  "productionQuantity": 5000,
  "dailySchedules": [...]
}
```

### نتیجه

وقتی `productId` یا `productCode` را ارسال کنید، API به طور خودکار:

1. به Product Warehouse API متصل می‌شود
2. اطلاعات محصول را دریافت می‌کند
3. نام محصول و کد محصول را در فرم ذخیره می‌کند

## تنظیمات

### appsettings.json

```json
{
  "ProductWarehouseApi": {
    "BaseUrl": "https://localhost:7090"
  }
}
```

**نکته:** آدرس Product Warehouse API را بر اساس محیط خود تنظیم کنید.

## نمونه کد فرانت‌اند

### دریافت لیست محصولات

```javascript
async function getProducts(search = "", page = 1) {
  const token = localStorage.getItem("authToken");

  const response = await fetch(
    `https://localhost:5001/api/Products?search=${search}&page=${page}&pageSize=20`,
    {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    }
  );

  const data = await response.json();
  return data;
}

// استفاده
const products = await getProducts("20B1W");
console.log(products.products); // آرایه محصولات
console.log(products.totalCount); // تعداد کل
```

### ایجاد فرم با محصول از Product Warehouse

```javascript
async function createProductionFormWithProduct(productId) {
  const token = localStorage.getItem("authToken");

  const formData = {
    productId: productId, // شناسه محصول از Product Warehouse
    productType: "صنعتی",
    productionStartDate: "2024-01-01",
    productionEndDate: "2024-01-07",
    productionQuantity: 5000,
    dailySchedules: [
      {
        dayNumber: 1,
        dayName: "شنبه",
        productionAmount: 720,
        startTime: "08:00",
        endTime: "16:00",
      },
    ],
  };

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

### کامپوننت جستجوی محصول (React)

```jsx
import { useState, useEffect } from "react";

function ProductSelector({ onSelectProduct }) {
  const [products, setProducts] = useState([]);
  const [search, setSearch] = useState("");
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    const fetchProducts = async () => {
      if (search.length < 2) return;

      setLoading(true);
      try {
        const token = localStorage.getItem("authToken");
        const response = await fetch(
          `https://localhost:5001/api/Products?search=${search}`,
          {
            headers: {
              Authorization: `Bearer ${token}`,
            },
          }
        );

        const data = await response.json();
        setProducts(data.products);
      } catch (error) {
        console.error("خطا در دریافت محصولات:", error);
      } finally {
        setLoading(false);
      }
    };

    const debounce = setTimeout(fetchProducts, 500);
    return () => clearTimeout(debounce);
  }, [search]);

  return (
    <div>
      <input
        type="text"
        placeholder="جستجوی محصول (کد یا نام)"
        value={search}
        onChange={(e) => setSearch(e.target.value)}
      />

      {loading && <div>در حال بارگذاری...</div>}

      <ul>
        {products.map((product) => (
          <li
            key={product.id}
            onClick={() => onSelectProduct(product)}
            style={{ cursor: "pointer" }}
          >
            <strong>{product.productCode}</strong> - {product.productName}
            <br />
            <small>موجودی: {product.currentInventory} پالت</small>
          </li>
        ))}
      </ul>
    </div>
  );
}

export default ProductSelector;
```

## مدیریت خطا

### خطاهای احتمالی

1. **Product Warehouse API در دسترس نیست**

   - فرم تولید همچنان ایجاد می‌شود
   - Log در سمت سرور ثبت می‌شود
   - باید نام محصول را دستی وارد کنید

2. **محصول یافت نشد**

   - Log هشدار ثبت می‌شود
   - فرم با اطلاعات وارد شده ایجاد می‌شود

3. **Token نامعتبر**
   - خطای 401 دریافت می‌شود
   - باید دوباره لاگین کنید

### مثال مدیریت خطا

```javascript
async function createFormSafely(formData) {
  try {
    const token = localStorage.getItem("authToken");
    const response = await fetch("https://localhost:5001/api/ProductionForms", {
      method: "POST",
      headers: {
        Authorization: `Bearer ${token}`,
        "Content-Type": "application/json",
      },
      body: JSON.stringify(formData),
    });

    if (response.status === 401) {
      alert("نشست شما منقضی شده، لطفا دوباره وارد شوید");
      window.location.href = "/login";
      return null;
    }

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.message || "خطا در ایجاد فرم");
    }

    return await response.json();
  } catch (error) {
    console.error("خطا:", error);
    alert("خطا در ایجاد فرم تولید");
    return null;
  }
}
```

## نکات عملکردی

### 1. Cache کردن محصولات

برای بهبود عملکرد، محصولات پرکاربرد را Cache کنید:

```javascript
const productCache = new Map();

async function getProductWithCache(productId) {
  if (productCache.has(productId)) {
    return productCache.get(productId);
  }

  const product = await fetch(`/api/Products/${productId}`);
  productCache.set(productId, product);
  return product;
}
```

### 2. Pagination

برای لیست‌های بزرگ از Pagination استفاده کنید:

```javascript
function ProductList() {
  const [page, setPage] = useState(1);
  const [products, setProducts] = useState([]);
  const [totalPages, setTotalPages] = useState(0);

  useEffect(() => {
    async function load() {
      const data = await getProducts("", page);
      setProducts(data.products);
      setTotalPages(Math.ceil(data.totalCount / data.pageSize));
    }
    load();
  }, [page]);

  return (
    <div>
      {/* لیست محصولات */}
      <Pagination
        currentPage={page}
        totalPages={totalPages}
        onPageChange={setPage}
      />
    </div>
  );
}
```

## تست API

### با Swagger

1. مرورگر را باز کنید: `https://localhost:5001`
2. روی **Authorize** کلیک کنید
3. Token خود را وارد کنید
4. Endpoint های `/api/Products` را تست کنید

### با Postman

```
# 1. دریافت Token از JarApi
POST http://localhost:5000/api/Auth/login
Body: { "personnelCode": "...", "password": "..." }

# 2. کپی Token از Response

# 3. فراخوانی Products API
GET https://localhost:5001/api/Products
Headers: Authorization: Bearer YOUR_TOKEN
```

## اجرای APIها

### 1. اجرای Product Warehouse API

```bash
cd "C:\Users\mh.derakhshesh\Desktop\Product warehouse\ProductWarehouseApi"
dotnet run
```

پورت پیش‌فرض: `https://localhost:7090`

### 2. اجرای JarApi (احراز هویت)

```bash
cd "C:\Users\mh.derakhshesh\Desktop\JarApi"
dotnet run
```

پورت پیش‌فرض: `http://localhost:5000`

### 3. اجرای Production Planning API

```bash
cd "c:\Users\mh.derakhshesh\Desktop\Production planning\ProductionPlanningApi"
dotnet run
```

پورت پیش‌فرض: `https://localhost:5001`

## خطایابی

### بررسی اتصال

```bash
# تست اتصال به Product Warehouse API
curl -k https://localhost:7090/api/Products \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### بررسی Logs

Logs در کنسول نمایش داده می‌شوند:

```
info: ProductionPlanningApi.Services.ProductWarehouseService[0]
      اطلاعات محصول 20B1W از Product Warehouse دریافت شد
```

```
warn: ProductionPlanningApi.Controllers.ProductionFormsController[0]
      محصول با شناسه 999 در Product Warehouse یافت نشد
```

## امنیت

- ✅ تمام درخواست‌ها نیاز به JWT Token دارند
- ✅ Token به Product Warehouse API ارسال می‌شود
- ✅ هر سه API از همان تنظیمات JWT استفاده می‌کنند
- ✅ HTTPS برای ارتباطات استفاده می‌شود

## پشتیبانی

در صورت بروز مشکل:

1. لاگ‌ها را بررسی کنید
2. از Swagger برای تست استفاده کنید
3. اطمینان حاصل کنید هر سه API در حال اجرا هستند
