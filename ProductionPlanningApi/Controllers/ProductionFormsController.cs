using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionPlanningApi.Data;
using ProductionPlanningApi.Models;
using ProductionPlanningApi.DTOs;
using Microsoft.AspNetCore.Authorization;
using ProductionPlanningApi.Services;

namespace ProductionPlanningApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // نیاز به احراز هویت برای تمام Endpoint ها
    public class ProductionFormsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IProductWarehouseService _productService;
        private readonly ILogger<ProductionFormsController> _logger;

        public ProductionFormsController(
            ApplicationDbContext context,
            IProductWarehouseService productService,
            ILogger<ProductionFormsController> logger)
        {
            _context = context;
            _productService = productService;
            _logger = logger;
        }

        /// <summary>
        /// دریافت لیست تمام فرم‌های تولید
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductionFormResponseDto>>> GetProductionForms()
        {
            var forms = await _context.ProductionForms
                .Include(p => p.DailySchedules)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();

            var response = forms.Select(MapToResponseDto).ToList();
            return Ok(response);
        }

        /// <summary>
        /// دریافت یک فرم تولید با شناسه
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductionFormResponseDto>> GetProductionForm(int id)
        {
            var form = await _context.ProductionForms
                .Include(p => p.DailySchedules)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (form == null)
            {
                return NotFound(new { message = "فرم تولید یافت نشد" });
            }

            return Ok(MapToResponseDto(form));
        }



        /// <summary>
        /// ایجاد فرم تولید جدید
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ProductionFormResponseDto>> CreateProductionForm(ProductionFormDto dto)
        {
            // اگر ProductId یا ProductCode داده شده، اطلاعات محصول را از Product Warehouse بگیر
            if (dto.ProductId.HasValue || !string.IsNullOrEmpty(dto.ProductCode))
            {
                var token = GetTokenFromHeader();
                ProductWarehouseDto? product = null;

                if (dto.ProductId.HasValue)
                {
                    product = await _productService.GetProductByIdAsync(dto.ProductId.Value, token);
                }
                else if (!string.IsNullOrEmpty(dto.ProductCode))
                {
                    product = await _productService.GetProductByCodeAsync(dto.ProductCode, token);
                }

                if (product != null)
                {
                    // پر کردن اطلاعات محصول از Product Warehouse
                    dto.ProductName = product.ProductName;
                    dto.ProductCode = product.ProductCode;
                    _logger.LogInformation($"اطلاعات محصول {product.ProductCode} از Product Warehouse دریافت شد");
                }
                else
                {
                    _logger.LogWarning($"محصول با شناسه {dto.ProductId} یا کد {dto.ProductCode} در Product Warehouse یافت نشد");
                }
            }

            var form = MapToEntity(dto);
            form.CreatedDate = DateTime.Now;

            _context.ProductionForms.Add(form);
            await _context.SaveChangesAsync();

            var response = MapToResponseDto(form);
            return CreatedAtAction(nameof(GetProductionForm), new { id = form.Id }, response);
        }

        /// <summary>
        /// بروزرسانی فرم تولید
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProductionForm(int id, ProductionFormDto dto)
        {
            var form = await _context.ProductionForms
                .Include(p => p.DailySchedules)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (form == null)
            {
                return NotFound(new { message = "فرم تولید یافت نشد" });
            }

            // به‌روزرسانی فرم
            UpdateEntity(form, dto);

            // حذف برنامه‌های روزانه قبلی
            _context.DailySchedules.RemoveRange(form.DailySchedules);

            // افزودن برنامه‌های روزانه جدید
            if (dto.DailySchedules != null && dto.DailySchedules.Any())
            {
                form.DailySchedules = dto.DailySchedules.Select(d => new DailySchedule
                {
                    ProductionFormId = form.Id,
                    DayNumber = d.DayNumber,
                    DayName = d.DayName,
                    Date = d.Date,
                    ProductionAmount = d.ProductionAmount,
                    StartTime = d.StartTime,
                    EndTime = d.EndTime,
                    Notes = d.Notes
                }).ToList();
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// حذف فرم تولید
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductionForm(int id)
        {
            var form = await _context.ProductionForms.FindAsync(id);
            
            if (form == null)
            {
                return NotFound(new { message = "فرم تولید یافت نشد" });
            }

            _context.ProductionForms.Remove(form);
            await _context.SaveChangesAsync();

            return Ok(new { message = "فرم تولید با موفقیت حذف شد" });
        }

        #region Helper Methods

        private ProductionForm MapToEntity(ProductionFormDto dto)
        {
            var form = new ProductionForm
            {
                InquiryNumber = dto.InquiryNumber,
                ProductId = dto.ProductId,
                ProductCode = dto.ProductCode,
                ProductType = dto.ProductType,
                ProductName = dto.ProductName,
                ProductionStartDate = dto.ProductionStartDate,
                ProductionEndDate = dto.ProductionEndDate,
                QuantityPerPallet = dto.QuantityPerPallet,
                Range = dto.Range,
                ProductionQuantity = dto.ProductionQuantity,
                MachineCondition = dto.MachineCondition,
                MoldCount = dto.MoldCount,
                ColorCount = dto.ColorCount,
                PalletCount = dto.PalletCount,
                ProductRates = dto.ProductRates,
                PackagePhase = dto.PackagePhase,
                PackageDiameter = dto.PackageDiameter,
                TotalTemperature = dto.TotalTemperature,
                Packaging = dto.Packaging,
                SpecialEquipment = dto.SpecialEquipment,
                ApprovedSpecifications = dto.ApprovedSpecifications,
                PreparationTime = dto.PreparationTime,
                GoodPeriod = dto.GoodPeriod,
                Guidance = dto.Guidance,
                ColoringInspectionGuidance = dto.ColoringInspectionGuidance,
                BabakSignature = dto.BabakSignature,
                SubmissionDate = dto.SubmissionDate,
                PlanningSignature = dto.PlanningSignature,
                PlanningSignatureDate = dto.PlanningSignatureDate,
                QualityControlSignature = dto.QualityControlSignature,
                QualityControlSignatureDate = dto.QualityControlSignatureDate
            };

            if (dto.DailySchedules != null && dto.DailySchedules.Any())
            {
                form.DailySchedules = dto.DailySchedules.Select(d => new DailySchedule
                {
                    DayNumber = d.DayNumber,
                    DayName = d.DayName,
                    Date = d.Date,
                    ProductionAmount = d.ProductionAmount,
                    StartTime = d.StartTime,
                    EndTime = d.EndTime,
                    Notes = d.Notes
                }).ToList();
            }

            return form;
        }

        private void UpdateEntity(ProductionForm form, ProductionFormDto dto)
        {

            form.InquiryNumber = dto.InquiryNumber;
            form.ProductId = dto.ProductId;
            form.ProductCode = dto.ProductCode;
            form.ProductType = dto.ProductType;
            form.ProductName = dto.ProductName;
            form.ProductionStartDate = dto.ProductionStartDate;
            form.ProductionEndDate = dto.ProductionEndDate;
            form.QuantityPerPallet = dto.QuantityPerPallet;
            form.Range = dto.Range;
            form.ProductionQuantity = dto.ProductionQuantity;
            form.MachineCondition = dto.MachineCondition;
            form.MoldCount = dto.MoldCount;
            form.ColorCount = dto.ColorCount;
            form.PalletCount = dto.PalletCount;
            form.ProductRates = dto.ProductRates;
            form.PackagePhase = dto.PackagePhase;
            form.PackageDiameter = dto.PackageDiameter;
            form.TotalTemperature = dto.TotalTemperature;
            form.Packaging = dto.Packaging;
            form.SpecialEquipment = dto.SpecialEquipment;
            form.ApprovedSpecifications = dto.ApprovedSpecifications;
            form.PreparationTime = dto.PreparationTime;
            form.GoodPeriod = dto.GoodPeriod;
            form.Guidance = dto.Guidance;
            form.ColoringInspectionGuidance = dto.ColoringInspectionGuidance;
            form.BabakSignature = dto.BabakSignature;
            form.SubmissionDate = dto.SubmissionDate;
            form.PlanningSignature = dto.PlanningSignature;
            form.PlanningSignatureDate = dto.PlanningSignatureDate;
            form.QualityControlSignature = dto.QualityControlSignature;
            form.QualityControlSignatureDate = dto.QualityControlSignatureDate;
        }

        private ProductionFormResponseDto MapToResponseDto(ProductionForm form)
        {
            return new ProductionFormResponseDto
            {
                Id = form.Id,
                CreatedDate = form.CreatedDate,

                InquiryNumber = form.InquiryNumber,
                ProductId = form.ProductId,
                ProductCode = form.ProductCode,
                ProductType = form.ProductType,
                ProductName = form.ProductName,
                ProductionStartDate = form.ProductionStartDate,
                ProductionEndDate = form.ProductionEndDate,
                QuantityPerPallet = form.QuantityPerPallet,
                Range = form.Range,
                ProductionQuantity = form.ProductionQuantity,
                MachineCondition = form.MachineCondition,
                MoldCount = form.MoldCount,
                ColorCount = form.ColorCount,
                PalletCount = form.PalletCount,
                ProductRates = form.ProductRates,
                PackagePhase = form.PackagePhase,
                PackageDiameter = form.PackageDiameter,
                TotalTemperature = form.TotalTemperature,
                Packaging = form.Packaging,
                SpecialEquipment = form.SpecialEquipment,
                ApprovedSpecifications = form.ApprovedSpecifications,
                PreparationTime = form.PreparationTime,
                GoodPeriod = form.GoodPeriod,
                Guidance = form.Guidance,
                ColoringInspectionGuidance = form.ColoringInspectionGuidance,
                BabakSignature = form.BabakSignature,
                SubmissionDate = form.SubmissionDate,
                PlanningSignature = form.PlanningSignature,
                PlanningSignatureDate = form.PlanningSignatureDate,
                QualityControlSignature = form.QualityControlSignature,
                QualityControlSignatureDate = form.QualityControlSignatureDate,
                DailySchedules = form.DailySchedules?.Select(d => new DailyScheduleDto
                {
                    DayNumber = d.DayNumber,
                    DayName = d.DayName,
                    Date = d.Date,
                    ProductionAmount = d.ProductionAmount,
                    StartTime = d.StartTime,
                    EndTime = d.EndTime,
                    Notes = d.Notes
                }).ToList()
            };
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

        #endregion
    }
}
