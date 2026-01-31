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
    public class LineChangeAnnouncementFormsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<LineChangeAnnouncementFormsController> _logger;

        public LineChangeAnnouncementFormsController(
            ApplicationDbContext context,
            ILogger<LineChangeAnnouncementFormsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// دریافت تمامی فرم‌های اعلام تعویض خط (F0203)
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LineChangeAnnouncementFormDto>>> GetForms()
        {
            var forms = await _context.LineChangeAnnouncementForms
                .Include(f => f.LineChangeDetails)
                .OrderByDescending(f => f.Id)
                .ToListAsync();

            var formsDto = forms.Select(f => MapToDto(f)).ToList();

            return Ok(formsDto);
        }

        /// <summary>
        /// دریافت یک فرم اعلام تعویض خط با شناسه
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<LineChangeAnnouncementFormDto>> GetForm(int id)
        {
            var form = await _context.LineChangeAnnouncementForms
                .Include(f => f.LineChangeDetails)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (form == null)
            {
                return NotFound(new { message = "فرم اعلام تعویض خط یافت نشد" });
            }

            return Ok(MapToDto(form));
        }

        /// <summary>
        /// جستجو فرم‌های اعلام تعویض خط با شماره فرم
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<LineChangeAnnouncementFormDto>>> SearchByNumber([FromQuery] string number)
        {
            if (string.IsNullOrWhiteSpace(number))
            {
                return BadRequest(new { message = "شماره فرم الزامی است" });
            }

            var forms = await _context.LineChangeAnnouncementForms
                .Include(f => f.LineChangeDetails)
                .Where(f => f.Number.Contains(number))
                .OrderByDescending(f => f.Id)
                .ToListAsync();

            var formsDto = forms.Select(f => MapToDto(f)).ToList();

            return Ok(formsDto);
        }

        /// <summary>
        /// ایجاد فرم اعلام تعویض خط جدید
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<LineChangeAnnouncementFormDto>> CreateForm([FromBody] LineChangeAnnouncementFormDto dto)
        {
            try
            {
                var form = new LineChangeAnnouncementForm
                {
                    Number = dto.Number,
                    Addressee = dto.Addressee,
                    Description = dto.Description,
                    PlanningManagerSignature = dto.PlanningManagerSignature,
                    FactoryManagerSignature = dto.FactoryManagerSignature,
                    LineChangeDetails = dto.LineChangeDetails.Select((detail, index) => new LineChangeDetail
                    {
                        LineNumber = detail.LineNumber,
                        CurrentProductName = detail.CurrentProductName,
                        CurrentProductCode = detail.CurrentProductCode,
                        CurrentProductId = detail.CurrentProductId,
                        NextProductName = detail.NextProductName,
                        NextProductCode = detail.NextProductCode,
                        NextProductId = detail.NextProductId,
                        AverageProductionPerShift = detail.AverageProductionPerShift,
                        RemainingProduction = detail.RemainingProduction,
                        LineChangeDate = detail.LineChangeDate,
                        LineChangeTime = detail.LineChangeTime,
                        DisplayOrder = index + 1
                    }).ToList()
                };

                _context.LineChangeAnnouncementForms.Add(form);
                await _context.SaveChangesAsync();

                _logger.LogInformation("فرم اعلام تعویض خط جدید با شناسه {FormId} ایجاد شد", form.Id);

                return CreatedAtAction(nameof(GetForm), new { id = form.Id }, MapToDto(form));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطا در ایجاد فرم اعلام تعویض خط");
                return StatusCode(500, new { message = "خطا در ایجاد فرم اعلام تعویض خط", error = ex.Message });
            }
        }

        /// <summary>
        /// ویرایش فرم اعلام تعویض خط
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<LineChangeAnnouncementFormDto>> UpdateForm(int id, [FromBody] LineChangeAnnouncementFormDto dto)
        {
            try
            {
                var form = await _context.LineChangeAnnouncementForms
                    .Include(f => f.LineChangeDetails)
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (form == null)
                {
                    return NotFound(new { message = "فرم اعلام تعویض خط یافت نشد" });
                }

                // به‌روزرسانی اطلاعات اصلی
                form.Number = dto.Number;
                form.Addressee = dto.Addressee;
                form.Description = dto.Description;
                form.PlanningManagerSignature = dto.PlanningManagerSignature;
                form.FactoryManagerSignature = dto.FactoryManagerSignature;

                // حذف جزئیات قدیمی
                _context.LineChangeDetails.RemoveRange(form.LineChangeDetails);

                // افزودن جزئیات جدید
                form.LineChangeDetails = dto.LineChangeDetails.Select((detail, index) => new LineChangeDetail
                {
                    LineChangeAnnouncementFormId = form.Id,
                    LineNumber = detail.LineNumber,
                    CurrentProductName = detail.CurrentProductName,
                    CurrentProductCode = detail.CurrentProductCode,
                    CurrentProductId = detail.CurrentProductId,
                    NextProductName = detail.NextProductName,
                    NextProductCode = detail.NextProductCode,
                    NextProductId = detail.NextProductId,
                    AverageProductionPerShift = detail.AverageProductionPerShift,
                    RemainingProduction = detail.RemainingProduction,
                    LineChangeDate = detail.LineChangeDate,
                    LineChangeTime = detail.LineChangeTime,
                    DisplayOrder = index + 1
                }).ToList();

                await _context.SaveChangesAsync();

                _logger.LogInformation("فرم اعلام تعویض خط با شناسه {FormId} به‌روزرسانی شد", form.Id);

                return Ok(MapToDto(form));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطا در به‌روزرسانی فرم اعلام تعویض خط با شناسه {FormId}", id);
                return StatusCode(500, new { message = "خطا در به‌روزرسانی فرم اعلام تعویض خط", error = ex.Message });
            }
        }

        /// <summary>
        /// حذف فرم اعلام تعویض خط
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteForm(int id)
        {
            try
            {
                var form = await _context.LineChangeAnnouncementForms.FindAsync(id);

                if (form == null)
                {
                    return NotFound(new { message = "فرم اعلام تعویض خط یافت نشد" });
                }

                _context.LineChangeAnnouncementForms.Remove(form);
                await _context.SaveChangesAsync();

                _logger.LogInformation("فرم اعلام تعویض خط با شناسه {FormId} حذف شد", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطا در حذف فرم اعلام تعویض خط با شناسه {FormId}", id);
                return StatusCode(500, new { message = "خطا در حذف فرم اعلام تعویض خط", error = ex.Message });
            }
        }

        private LineChangeAnnouncementFormDto MapToDto(LineChangeAnnouncementForm form)
        {
                return new LineChangeAnnouncementFormDto
            {
                Id = form.Id,
                Number = form.Number,
                Addressee = form.Addressee,
                Description = form.Description,
                PlanningManagerSignature = form.PlanningManagerSignature,
                FactoryManagerSignature = form.FactoryManagerSignature,
                LineChangeDetails = form.LineChangeDetails
                    .OrderBy(d => d.DisplayOrder)
                    .Select(d => new LineChangeDetailDto
                    {
                        Id = d.Id,
                        LineNumber = d.LineNumber,
                        CurrentProductName = d.CurrentProductName,
                        CurrentProductCode = d.CurrentProductCode,
                        CurrentProductId = d.CurrentProductId,
                        NextProductName = d.NextProductName,
                        NextProductCode = d.NextProductCode,
                        NextProductId = d.NextProductId,
                        AverageProductionPerShift = d.AverageProductionPerShift,
                        RemainingProduction = d.RemainingProduction,
                        LineChangeDate = d.LineChangeDate,
                        LineChangeTime = d.LineChangeTime,
                        DisplayOrder = d.DisplayOrder
                    }).ToList()
            };
        }
    }
}
