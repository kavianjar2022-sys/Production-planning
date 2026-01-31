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
    [Authorize]
    public class EquipmentControlFormsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IProductWarehouseService _productService;
        private readonly ILogger<EquipmentControlFormsController> _logger;

        public EquipmentControlFormsController(
            ApplicationDbContext context,
            IProductWarehouseService productService,
            ILogger<EquipmentControlFormsController> logger)
        {
            _context = context;
            _productService = productService;
            _logger = logger;
        }

        /// <summary>
        /// دریافت لیست تمام فرم‌های کنترل تجهیزات
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EquipmentControlFormResponseDto>>> GetEquipmentControlForms()
        {
            var forms = await _context.EquipmentControlForms
                .Include(e => e.LineEquipments)
                .Include(e => e.PackagingEquipments)
                .OrderByDescending(e => e.CreatedDate)
                .ToListAsync();

            var response = forms.Select(MapToResponseDto).ToList();
            return Ok(response);
        }

        /// <summary>
        /// دریافت یک فرم کنترل تجهیزات با شناسه
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<EquipmentControlFormResponseDto>> GetEquipmentControlForm(int id)
        {
            var form = await _context.EquipmentControlForms
                .Include(e => e.LineEquipments)
                .Include(e => e.PackagingEquipments)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (form == null)
            {
                return NotFound(new { message = "فرم کنترل تجهیزات یافت نشد" });
            }

            return Ok(MapToResponseDto(form));
        }



        /// <summary>
        /// ایجاد فرم کنترل تجهیزات جدید
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<EquipmentControlFormResponseDto>> CreateEquipmentControlForm(EquipmentControlFormDto dto)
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

            _context.EquipmentControlForms.Add(form);
            await _context.SaveChangesAsync();

            var response = MapToResponseDto(form);
            return CreatedAtAction(nameof(GetEquipmentControlForm), new { id = form.Id }, response);
        }

        /// <summary>
        /// بروزرسانی فرم کنترل تجهیزات
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEquipmentControlForm(int id, EquipmentControlFormDto dto)
        {
            var form = await _context.EquipmentControlForms
                .Include(e => e.LineEquipments)
                .Include(e => e.PackagingEquipments)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (form == null)
            {
                return NotFound(new { message = "فرم کنترل تجهیزات یافت نشد" });
            }

            // به‌روزرسانی فرم
            UpdateEntity(form, dto);

            // حذف تجهیزات خط قبلی
            _context.LineEquipments.RemoveRange(form.LineEquipments);

            // حذف تجهیزات بسته‌بندی قبلی
            _context.PackagingEquipments.RemoveRange(form.PackagingEquipments);

            // افزودن تجهیزات خط جدید
            if (dto.LineEquipments != null && dto.LineEquipments.Any())
            {
                form.LineEquipments = dto.LineEquipments.Select(l => new LineEquipment
                {
                    EquipmentControlFormId = form.Id,
                    EquipmentType = l.EquipmentType,
                    Quantity = l.Quantity,
                    AvailableQuantity = l.AvailableQuantity,
                    SupplyDate = l.SupplyDate,
                    Notes = l.Notes,
                    DisplayOrder = l.DisplayOrder
                }).ToList();
            }

            // افزودن تجهیزات بسته‌بندی جدید
            if (dto.PackagingEquipments != null && dto.PackagingEquipments.Any())
            {
                form.PackagingEquipments = dto.PackagingEquipments.Select(p => new PackagingEquipment
                {
                    EquipmentControlFormId = form.Id,
                    EquipmentName = p.EquipmentName,
                    Quantity = p.Quantity,
                    AvailableQuantity = p.AvailableQuantity,
                    SupplyDate = p.SupplyDate,
                    Notes = p.Notes,
                    DisplayOrder = p.DisplayOrder
                }).ToList();
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// حذف فرم کنترل تجهیزات
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEquipmentControlForm(int id)
        {
            var form = await _context.EquipmentControlForms.FindAsync(id);

            if (form == null)
            {
                return NotFound(new { message = "فرم کنترل تجهیزات یافت نشد" });
            }

            _context.EquipmentControlForms.Remove(form);
            await _context.SaveChangesAsync();

            return Ok(new { message = "فرم کنترل تجهیزات با موفقیت حذف شد" });
        }

        #region Helper Methods

        private EquipmentControlForm MapToEntity(EquipmentControlFormDto dto)
        {
            var form = new EquipmentControlForm
            {
                FormDate = dto.FormDate,
                InquiryNumber = dto.InquiryNumber,
                ProductType = dto.ProductType,
                LineNumber = dto.LineNumber,
                ProductId = dto.ProductId,
                ProductCode = dto.ProductCode,
                ProductName = dto.ProductName,
                OrderQuantity = dto.OrderQuantity,
                WarehouseControlDate = dto.WarehouseControlDate,
                GuidanceControlDate = dto.GuidanceControlDate,
                MachineInspectionDate = dto.MachineInspectionDate,
                DateAndName = dto.DateAndName,
                MachineBuildDate = dto.MachineBuildDate,
                FirstLineControlFirst = dto.FirstLineControlFirst,
                FirstLineControlSecond = dto.FirstLineControlSecond,
                EBIKeys = dto.EBIKeys,
                HeadGauger = dto.HeadGauger,
                Rollers = dto.Rollers,
                PlasticCutter = dto.PlasticCutter,
                ColdHandBase = dto.ColdHandBase,
                IsTestMapAvailable = dto.IsTestMapAvailable,
                TestMapNotes = dto.TestMapNotes,
                PlanningExpertSignature = dto.PlanningExpertSignature,
                PlanningExpertSignatureDate = dto.PlanningExpertSignatureDate,
                QCSupervisorSignature = dto.QCSupervisorSignature,
                QCSupervisorSignatureDate = dto.QCSupervisorSignatureDate,
                DesignSupervisorSignature = dto.DesignSupervisorSignature,
                DesignSupervisorSignatureDate = dto.DesignSupervisorSignatureDate,
                ManagementSignature = dto.ManagementSignature,
                ManagementSignatureDate = dto.ManagementSignatureDate,
                PackagingManagerSignature = dto.PackagingManagerSignature,
                PackagingManagerSignatureDate = dto.PackagingManagerSignatureDate
            };

            if (dto.LineEquipments != null && dto.LineEquipments.Any())
            {
                form.LineEquipments = dto.LineEquipments.Select(l => new LineEquipment
                {
                    EquipmentType = l.EquipmentType,
                    Quantity = l.Quantity,
                    AvailableQuantity = l.AvailableQuantity,
                    SupplyDate = l.SupplyDate,
                    Notes = l.Notes,
                    DisplayOrder = l.DisplayOrder
                }).ToList();
            }

            if (dto.PackagingEquipments != null && dto.PackagingEquipments.Any())
            {
                form.PackagingEquipments = dto.PackagingEquipments.Select(p => new PackagingEquipment
                {
                    EquipmentName = p.EquipmentName,
                    Quantity = p.Quantity,
                    AvailableQuantity = p.AvailableQuantity,
                    SupplyDate = p.SupplyDate,
                    Notes = p.Notes,
                    DisplayOrder = p.DisplayOrder
                }).ToList();
            }

            return form;
        }

        private void UpdateEntity(EquipmentControlForm form, EquipmentControlFormDto dto)
        {
            form.FormDate = dto.FormDate;
            form.InquiryNumber = dto.InquiryNumber;
            form.ProductType = dto.ProductType;
            form.LineNumber = dto.LineNumber;
            form.ProductId = dto.ProductId;
            form.ProductCode = dto.ProductCode;
            form.ProductName = dto.ProductName;
            form.OrderQuantity = dto.OrderQuantity;
            form.WarehouseControlDate = dto.WarehouseControlDate;
            form.GuidanceControlDate = dto.GuidanceControlDate;
            form.MachineInspectionDate = dto.MachineInspectionDate;
            form.DateAndName = dto.DateAndName;
            form.MachineBuildDate = dto.MachineBuildDate;
            form.FirstLineControlFirst = dto.FirstLineControlFirst;
            form.FirstLineControlSecond = dto.FirstLineControlSecond;
            form.EBIKeys = dto.EBIKeys;
            form.HeadGauger = dto.HeadGauger;
            form.Rollers = dto.Rollers;
            form.PlasticCutter = dto.PlasticCutter;
            form.ColdHandBase = dto.ColdHandBase;
            form.IsTestMapAvailable = dto.IsTestMapAvailable;
            form.TestMapNotes = dto.TestMapNotes;
            form.PlanningExpertSignature = dto.PlanningExpertSignature;
            form.PlanningExpertSignatureDate = dto.PlanningExpertSignatureDate;
            form.QCSupervisorSignature = dto.QCSupervisorSignature;
            form.QCSupervisorSignatureDate = dto.QCSupervisorSignatureDate;
            form.DesignSupervisorSignature = dto.DesignSupervisorSignature;
            form.DesignSupervisorSignatureDate = dto.DesignSupervisorSignatureDate;
            form.ManagementSignature = dto.ManagementSignature;
            form.ManagementSignatureDate = dto.ManagementSignatureDate;
            form.PackagingManagerSignature = dto.PackagingManagerSignature;
            form.PackagingManagerSignatureDate = dto.PackagingManagerSignatureDate;
        }

        private EquipmentControlFormResponseDto MapToResponseDto(EquipmentControlForm form)
        {
            return new EquipmentControlFormResponseDto
            {
                Id = form.Id,
                CreatedDate = form.CreatedDate,
                FormDate = form.FormDate,
                InquiryNumber = form.InquiryNumber,
                ProductType = form.ProductType,
                LineNumber = form.LineNumber,
                ProductId = form.ProductId,
                ProductCode = form.ProductCode,
                ProductName = form.ProductName,
                OrderQuantity = form.OrderQuantity,
                WarehouseControlDate = form.WarehouseControlDate,
                GuidanceControlDate = form.GuidanceControlDate,
                MachineInspectionDate = form.MachineInspectionDate,
                DateAndName = form.DateAndName,
                MachineBuildDate = form.MachineBuildDate,
                FirstLineControlFirst = form.FirstLineControlFirst,
                FirstLineControlSecond = form.FirstLineControlSecond,
                EBIKeys = form.EBIKeys,
                HeadGauger = form.HeadGauger,
                Rollers = form.Rollers,
                PlasticCutter = form.PlasticCutter,
                ColdHandBase = form.ColdHandBase,
                IsTestMapAvailable = form.IsTestMapAvailable,
                TestMapNotes = form.TestMapNotes,
                PlanningExpertSignature = form.PlanningExpertSignature,
                PlanningExpertSignatureDate = form.PlanningExpertSignatureDate,
                QCSupervisorSignature = form.QCSupervisorSignature,
                QCSupervisorSignatureDate = form.QCSupervisorSignatureDate,
                DesignSupervisorSignature = form.DesignSupervisorSignature,
                DesignSupervisorSignatureDate = form.DesignSupervisorSignatureDate,
                ManagementSignature = form.ManagementSignature,
                ManagementSignatureDate = form.ManagementSignatureDate,
                PackagingManagerSignature = form.PackagingManagerSignature,
                PackagingManagerSignatureDate = form.PackagingManagerSignatureDate,
                LineEquipments = form.LineEquipments?.OrderBy(l => l.DisplayOrder).Select(l => new LineEquipmentDto
                {
                    EquipmentType = l.EquipmentType,
                    Quantity = l.Quantity,
                    AvailableQuantity = l.AvailableQuantity,
                    SupplyDate = l.SupplyDate,
                    Notes = l.Notes,
                    DisplayOrder = l.DisplayOrder
                }).ToList(),
                PackagingEquipments = form.PackagingEquipments?.OrderBy(p => p.DisplayOrder).Select(p => new PackagingEquipmentDto
                {
                    EquipmentName = p.EquipmentName,
                    Quantity = p.Quantity,
                    AvailableQuantity = p.AvailableQuantity,
                    SupplyDate = p.SupplyDate,
                    Notes = p.Notes,
                    DisplayOrder = p.DisplayOrder
                }).ToList()
            };
        }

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
