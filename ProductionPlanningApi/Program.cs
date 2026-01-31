using Microsoft.EntityFrameworkCore;
using ProductionPlanningApi.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// =======================================================================
// پیکربندی سرویس‌ها (Service Configuration)
// =======================================================================

builder.Services.AddControllers();

var defaultConnectionString = "Server=localhost;Database=ProductionPlanningDb;User Id=sa;Password=K@veh123*;TrustServerCertificate=True;MultipleActiveResultSets=true";
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? defaultConnectionString;
    options.UseSqlServer(connectionString);
});

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

if (string.IsNullOrEmpty(secretKey))
{
    throw new InvalidOperationException("JwtSettings:SecretKey is not configured. Please add it to appsettings.json or user secrets with a strong, sufficiently long value.");
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };

    if (builder.Environment.IsDevelopment())
    {
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Debug.WriteLine($"JWT Authentication failed: {context.Exception.Message}");
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                Debug.WriteLine("JWT Token validated successfully.");
                return Task.CompletedTask;
            },
            OnChallenge = context =>
            {
                 Debug.WriteLine($"JWT Challenge: {context.Error}, {context.ErrorDescription}");
                 return Task.CompletedTask;
            }
        };
    }
});

builder.Services.AddAuthorization();

builder.Services.AddHttpClient<ProductionPlanningApi.Services.IProductWarehouseService, ProductionPlanningApi.Services.ProductWarehouseService>();

// =======================================================================
// !!! اصلاحیه برای خطای CORS !!!
// =======================================================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", policy =>
    {
        // Originهای مجاز را از تنظیمات (appsettings.json) می‌خوانیم.
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();

        if (allowedOrigins != null && allowedOrigins.Any())
        {
            // اگر Originهای مشخصی پیکربندی شده‌اند، آن‌ها را لیست می‌کنیم.
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials(); // می‌توانیم Credentials را مجاز کنیم
        }
        else
        {
            // اگر هیچ Origin مشخصی پیکربندی نشده است، بسته به محیط عمل می‌کنیم.
            if (builder.Environment.IsDevelopment())
            {
                // در محیط Development، اگر Origins مشخص نشده بود، می‌توانیم یک مجموعه پیش‌فرض برای توسعه قرار دهیم.
                // این لیست باید شامل Originهایی باشد که کلاینت فرانت‌اند شما در Dev از آن استفاده می‌کند.
                // مثلاً پورت 5173 برای Vite/React/Vue.
                // !!! مهم: این را با Origin واقعی فرانت‌اند Dev خود جایگزین کنید !!!
                policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173", "https://localhost:5173", "https://127.0.0.1:5173")
                      .AllowAnyMethod()
                      .AllowAnyHeader()
                      .AllowCredentials();
                 Debug.WriteLine("Warning: CORS policy using default development origins because 'Cors:AllowedOrigins' not found.");
            }
            else
            {
                // در Production، اگر Origins مشخص نشده باشد، باید یک تصمیم امنیتی سختگیرانه گرفت.
                // اینجا به عنوان یک خطا تلقی می‌شود، زیرا AllowAnyOrigin با Credentials در Production بسیار خطرناک است.
                throw new InvalidOperationException("CORS:AllowedOrigins is not configured for Production environment. It is highly recommended to specify allowed origins when using AllowCredentials.");
            }
        }
    });
});
// =======================================================================


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Production Planning API",
        Version = "v1",
        Description = "API برای مدیریت فرم‌های برنامه عملیاتی تولید"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "توکن JWT را وارد کنید. مثال: Bearer {your token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// =======================================================================
// پیکربندی Pipeline برنامه (Application Pipeline Configuration)
// =======================================================================

var app = builder.Build();

// if (app.Environment.IsDevelopment())
// {
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Production Planning API V1");
        c.RoutePrefix = string.Empty;
        c.DocumentTitle = "Production Planning API - Swagger UI";
        c.DefaultModelsExpandDepth(-1);
    });
// }
// else
// {
    // app.UseExceptionHandler("/Error");
    // app.UseHsts();
// }


app.UseRouting();

app.UseCors("AllowSpecificOrigins"); // اعمال سیاست CORS که بالا تعریف کردیم

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// !!! اصلاحیه برای مشکل wwwroot و StaticFiles (فایل‌های استاتیک) !!!
// اگر پوشه wwwroot وجود ندارد و برنامه شما API خالص است و نیازی به سرویس‌دهی فایل استاتیک ندارد،
// بهتر است app.UseStaticFiles() را کامنت کنید تا warning مربوط به wwwroot را دریافت نکنید.
// در غیر این صورت، مطمئن شوید که پوشه wwwroot در کنار ProductionPlanningApi.exe وجود دارد.
// اگر Swagger UI در روت اصلی است (RoutePrefix = string.Empty)، و فایل‌های استاتیک هم دارید،
// ممکن است تداخل ایجاد شود. برای یک API خالص با Swagger در روت اصلی، معمولاً app.UseStaticFiles() لازم نیست.
// app.UseStaticFiles();


app.Run();
