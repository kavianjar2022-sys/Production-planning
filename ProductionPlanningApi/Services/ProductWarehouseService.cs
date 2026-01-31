using ProductionPlanningApi.DTOs;
using System.Net.Http.Headers;
using System.Text.Json;

namespace ProductionPlanningApi.Services
{
    /// <summary>
    /// سرویس برای ارتباط با Product Warehouse API
    /// </summary>
    public interface IProductWarehouseService
    {
        Task<ProductWarehouseListDto?> GetProductsAsync(string? search = null, int page = 1, int pageSize = 10, string? token = null);
        Task<ProductWarehouseDto?> GetProductByIdAsync(int id, string? token = null);
        Task<ProductWarehouseDto?> GetProductByCodeAsync(string productCode, string? token = null);
    }

    public class ProductWarehouseService : IProductWarehouseService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProductWarehouseService> _logger;
        private readonly IConfiguration _configuration;

        public ProductWarehouseService(
            HttpClient httpClient,
            ILogger<ProductWarehouseService> logger,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;

            // تنظیم Base URL از appsettings
            var baseUrl = _configuration["ProductWarehouseApi:BaseUrl"] ?? "https://localhost:7090";
            _httpClient.BaseAddress = new Uri(baseUrl);
        }

        /// <summary>
        /// دریافت لیست محصولات
        /// </summary>
        public async Task<ProductWarehouseListDto?> GetProductsAsync(string? search = null, int page = 1, int pageSize = 10, string? token = null)
        {
            try
            {
                var queryParams = new List<string>();
                if (!string.IsNullOrEmpty(search))
                    queryParams.Add($"search={Uri.EscapeDataString(search)}");
                queryParams.Add($"page={page}");
                queryParams.Add($"pageSize={pageSize}");

                var queryString = string.Join("&", queryParams);
                
                // ایجاد request با توکن در header
                using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/Products?{queryString}");
                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }
                
                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"خطا در دریافت محصولات: {response.StatusCode}");
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();
                var products = JsonSerializer.Deserialize<List<ProductWarehouseDto>>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                // خواندن اطلاعات Pagination از Headers
                var totalCount = 0;
                if (response.Headers.TryGetValues("X-Total-Count", out var totalCountValues))
                {
                    int.TryParse(totalCountValues.FirstOrDefault(), out totalCount);
                }

                return new ProductWarehouseListDto
                {
                    Products = products ?? new List<ProductWarehouseDto>(),
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطا در ارتباط با Product Warehouse API");
                return null;
            }
        }

        /// <summary>
        /// دریافت یک محصول با شناسه
        /// </summary>
        public async Task<ProductWarehouseDto?> GetProductByIdAsync(int id, string? token = null)
        {
            try
            {
                // ایجاد request با توکن در header
                using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/Products/{id}");
                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"خطا در دریافت محصول با شناسه {id}: {response.StatusCode}");
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();
                var product = JsonSerializer.Deserialize<ProductWarehouseDto>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return product;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"خطا در دریافت محصول با شناسه {id}");
                return null;
            }
        }

        /// <summary>
        /// دریافت محصول با کد محصول
        /// </summary>
        public async Task<ProductWarehouseDto?> GetProductByCodeAsync(string productCode, string? token = null)
        {
            try
            {
                // جستجو با کد محصول و گرفتن اولین نتیجه
                var result = await GetProductsAsync(productCode, 1, 1, token);
                return result?.Products.FirstOrDefault(p => p.ProductCode == productCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"خطا در دریافت محصول با کد {productCode}");
                return null;
            }
        }
    }
}
