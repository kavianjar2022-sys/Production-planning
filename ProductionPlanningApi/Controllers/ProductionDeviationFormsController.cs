using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionPlanningApi.Data;
using ProductionPlanningApi.DTOs;
using ProductionPlanningApi.Models;

namespace ProductionPlanningApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductionDeviationFormsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductionDeviationFormsController> _logger;

        public ProductionDeviationFormsController(
            ApplicationDbContext context,
            ILogger<ProductionDeviationFormsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// دریافت تمامی فرم‌های انحراف برنامه ریزی تولید (F0205)
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductionDeviationFormDto>>> GetForms()
        {
            var forms = await _context.ProductionDeviationForms
                .Include(f => f.ProductionDeviationDetails)
                .OrderByDescending(f => f.FormDate)
                .ToListAsync();

            var formsDto = forms.Select(f => MapToDto(f)).ToList();

            return Ok(formsDto);
        }

        /// <summary>
        /// دریافت یک فرم انحراف برنامه ریزی تولید با شناسه
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductionDeviationFormDto>> GetForm(int id)
        {
            var form = await _context.ProductionDeviationForms
                .Include(f => f.ProductionDeviationDetails)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (form == null)
            {
                return NotFound(new { message = "فرم انحراف برنامه ریزی تولید یافت نشد" });
            }

            return Ok(MapToDto(form));
        }

        /// <summary>
        /// جستجو فرم‌های انحراف با شماره فرم
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<ProductionDeviationFormDto>>> SearchByNumber([FromQuery] string number)
        {
            if (string.IsNullOrWhiteSpace(number))
            {
                return BadRequest(new { message = "شماره فرم الزامی است" });
            }

            var forms = await _context.ProductionDeviationForms
                .Include(f => f.ProductionDeviationDetails)
                .Where(f => f.Number != null && f.Number.Contains(number))
                .OrderByDescending(f => f.FormDate)
                .ToListAsync();

            var formsDto = forms.Select(f => MapToDto(f)).ToList();

            return Ok(formsDto);
        }

        /// <summary>
        /// ایجاد فرم انحراف برنامه ریزی تولید جدید
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ProductionDeviationFormDto>> CreateForm([FromBody] ProductionDeviationFormDto dto)
        {
            try
            {
                var form = new ProductionDeviationForm
                {
                    Number = dto.Number,
                    FormDate = dto.FormDate,
                    Description = dto.Description,
                    PlanningExpertSignature = dto.PlanningExpertSignature,
                    FactoryManagementSignature = dto.FactoryManagementSignature,
                    ProductionDeviationDetails = dto.ProductionDeviationDetails.Select((detail, index) => new ProductionDeviationDetail
                    {
                        ProductionPlanNumber = detail.ProductionPlanNumber,
                        ProductName = detail.ProductName,
                        ProductCode = detail.ProductCode,
                        ProductId = detail.ProductId,
                        LineNumber = detail.LineNumber,
                        NominalQuantity = detail.NominalQuantity,
                        DeviationFromConfirmedProduction = detail.DeviationFromConfirmedProduction,
                        DeviationReasons = detail.DeviationReasons,
                        PlannedDays = detail.PlannedDays,
                        ActualProductionDays = detail.ActualProductionDays,
                        DeviationFromPlannedDays = detail.DeviationFromPlannedDays,
                        DisplayOrder = index + 1
                    }).ToList()
                };

                _context.ProductionDeviationForms.Add(form);
                await _context.SaveChangesAsync();

                _logger.LogInformation("فرم انحراف برنامه ریزی تولید جدید با شناسه {FormId} ایجاد شد", form.Id);

                return CreatedAtAction(nameof(GetForm), new { id = form.Id }, MapToDto(form));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطا در ایجاد فرم انحراف برنامه ریزی تولید");
                return StatusCode(500, new { message = "خطا در ایجاد فرم انحراف برنامه ریزی تولید", error = ex.Message });
            }
        }

        /// <summary>
        /// ویرایش فرم انحراف برنامه ریزی تولید
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductionDeviationFormDto>> UpdateForm(int id, [FromBody] ProductionDeviationFormDto dto)
        {
            try
            {
                var form = await _context.ProductionDeviationForms
                    .Include(f => f.ProductionDeviationDetails)
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (form == null)
                {
                    return NotFound(new { message = "فرم انحراف برنامه ریزی تولید یافت نشد" });
                }

                // به‌روزرسانی اطلاعات اصلی
                form.Number = dto.Number;
                form.FormDate = dto.FormDate;
                form.Description = dto.Description;
                form.PlanningExpertSignature = dto.PlanningExpertSignature;
                form.FactoryManagementSignature = dto.FactoryManagementSignature;

                // حذف جزئیات قدیمی
                _context.ProductionDeviationDetails.RemoveRange(form.ProductionDeviationDetails);

                // افزودن جزئیات جدید
                form.ProductionDeviationDetails = dto.ProductionDeviationDetails.Select((detail, index) => new ProductionDeviationDetail
                {
                    ProductionDeviationFormId = form.Id,
                    ProductionPlanNumber = detail.ProductionPlanNumber,
                    ProductName = detail.ProductName,
                    ProductCode = detail.ProductCode,
                    ProductId = detail.ProductId,
                    LineNumber = detail.LineNumber,
                    NominalQuantity = detail.NominalQuantity,
                    DeviationFromConfirmedProduction = detail.DeviationFromConfirmedProduction,
                    DeviationReasons = detail.DeviationReasons,
                    PlannedDays = detail.PlannedDays,
                    ActualProductionDays = detail.ActualProductionDays,
                    DeviationFromPlannedDays = detail.DeviationFromPlannedDays,
                    DisplayOrder = index + 1
                }).ToList();

                await _context.SaveChangesAsync();

                _logger.LogInformation("فرم انحراف برنامه ریزی تولید با شناسه {FormId} به‌روزرسانی شد", form.Id);

                return Ok(MapToDto(form));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطا در به‌روزرسانی فرم انحراف برنامه ریزی تولید با شناسه {FormId}", id);
                return StatusCode(500, new { message = "خطا در به‌روزرسانی فرم انحراف برنامه ریزی تولید", error = ex.Message });
            }
        }

        /// <summary>
        /// حذف فرم انحراف برنامه ریزی تولید
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteForm(int id)
        {
            try
            {
                var form = await _context.ProductionDeviationForms.FindAsync(id);

                if (form == null)
                {
                    return NotFound(new { message = "فرم انحراف برنامه ریزی تولید یافت نشد" });
                }

                _context.ProductionDeviationForms.Remove(form);
                await _context.SaveChangesAsync();

                _logger.LogInformation("فرم انحراف برنامه ریزی تولید با شناسه {FormId} حذف شد", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطا در حذف فرم انحراف برنامه ریزی تولید با شناسه {FormId}", id);
                return StatusCode(500, new { message = "خطا در حذف فرم انحراف برنامه ریزی تولید", error = ex.Message });
            }
        }

        private ProductionDeviationFormDto MapToDto(ProductionDeviationForm form)
        {
            return new ProductionDeviationFormDto
            {
                Id = form.Id,
                Number = form.Number,
                FormDate = form.FormDate,
                Description = form.Description,
                PlanningExpertSignature = form.PlanningExpertSignature,
                FactoryManagementSignature = form.FactoryManagementSignature,
                ProductionDeviationDetails = form.ProductionDeviationDetails
                    .OrderBy(d => d.DisplayOrder)
                    .Select(d => new ProductionDeviationDetailDto
                    {
                        Id = d.Id,
                        ProductionPlanNumber = d.ProductionPlanNumber,
                        ProductName = d.ProductName,
                        ProductCode = d.ProductCode,
                        ProductId = d.ProductId,
                        LineNumber = d.LineNumber,
                        NominalQuantity = d.NominalQuantity,
                        DeviationFromConfirmedProduction = d.DeviationFromConfirmedProduction,
                        DeviationReasons = d.DeviationReasons,
                        PlannedDays = d.PlannedDays,
                        ActualProductionDays = d.ActualProductionDays,
                        DeviationFromPlannedDays = d.DeviationFromPlannedDays,
                        DisplayOrder = d.DisplayOrder
                    }).ToList()
            };
        }
    }
}
