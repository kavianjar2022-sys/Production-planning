using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductionPlanningApi.DTOs;
using ProductionPlanningApi.Services;

namespace ProductionPlanningApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductWarehouseService _productService;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(
            IProductWarehouseService productService,
            ILogger<ProductsController> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        /// <summary>
        /// دریافت لیست محصولات از Product Warehouse API
        /// </summary>
        /// <param name="search">جستجو بر اساس کد یا نام محصول</param>
        /// <param name="page">شماره صفحه</param>
        /// <param name="pageSize">تعداد در صفحه</param>
        [HttpGet]
        public async Task<ActionResult<ProductWarehouseListDto>> GetProducts(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                // دریافت توکن از Header
                var token = GetTokenFromHeader();

                var products = await _productService.GetProductsAsync(search, page, pageSize, token);

                if (products == null)
                {
                    return StatusCode(500, new { message = "خطا در دریافت اطلاعات محصولات از Product Warehouse API" });
                }

                return Ok(products);
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "خطا در اتصال به Product Warehouse API");
                return StatusCode(503, new { message = "عدم دسترسی به سرویس محصولات. لطفا مطمئن شوید Product Warehouse API در حال اجراست.", error = httpEx.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطا در دریافت لیست محصولات");
                return StatusCode(500, new { message = "خطا در پردازش درخواست", error = ex.Message });
            }
        }

        /// <summary>
        /// دریافت اطلاعات یک محصول با شناسه
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductWarehouseDto>> GetProduct(int id)
        {
            try
            {
                var token = GetTokenFromHeader();
                var product = await _productService.GetProductByIdAsync(id, token);

                if (product == null)
                {
                    return NotFound(new { message = $"محصول با شناسه {id} یافت نشد" });
                }

                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"خطا در دریافت محصول با شناسه {id}");
                return StatusCode(500, new { message = "خطا در پردازش درخواست" });
            }
        }

        /// <summary>
        /// دریافت محصول با کد محصول
        /// </summary>
        [HttpGet("by-code/{productCode}")]
        public async Task<ActionResult<ProductWarehouseDto>> GetProductByCode(string productCode)
        {
            try
            {
                var token = GetTokenFromHeader();
                var product = await _productService.GetProductByCodeAsync(productCode, token);

                if (product == null)
                {
                    return NotFound(new { message = $"محصول با کد {productCode} یافت نشد" });
                }

                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"خطا در دریافت محصول با کد {productCode}");
                return StatusCode(500, new { message = "خطا در پردازش درخواست" });
            }
        }

        /// <summary>
        /// استخراج توکن از Authorization Header
        /// </summary>
        private string? GetTokenFromHeader()
        {
            var authHeader = Request.Headers["Authorization"].FirstOrDefault();
            if (authHeader != null && authHeader.StartsWith("Bearer "))
            {
                return authHeader.Substring("Bearer ".Length).Trim();
            }
            return null;
        }
    }
}
