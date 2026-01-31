using System.ComponentModel.DataAnnotations;

namespace ProductionPlanningApi.DTOs
{
    /// <summary>
    /// DTO برای ایجاد/ویرایش فرم کنترل تجهیزات
    /// </summary>
    public class EquipmentControlFormDto
    {
        [MaxLength(50)]
        public string? FormNumber { get; set; }

        [MaxLength(10)]
        public string? RevisionNumber { get; set; }

        public DateTime? RevisionDate { get; set; }

        public DateTime? FormDate { get; set; }

        [MaxLength(50)]
        public string? InquiryNumber { get; set; }

        [MaxLength(50)]
        public string? ProductType { get; set; }

        [MaxLength(50)]
        public string? LineNumber { get; set; }

        public int? ProductId { get; set; }

        [MaxLength(50)]
        public string? ProductCode { get; set; }

        [MaxLength(200)]
        public string? ProductName { get; set; }

        public int? OrderQuantity { get; set; }

        // تاریخ‌های کنترل
        public DateTime? WarehouseControlDate { get; set; }
        public DateTime? GuidanceControlDate { get; set; }
        public DateTime? MachineInspectionDate { get; set; }
        
        [MaxLength(200)]
        public string? DateAndName { get; set; }
        
        public DateTime? MachineBuildDate { get; set; }
        public DateTime? FirstLineControlFirst { get; set; }
        public DateTime? FirstLineControlSecond { get; set; }

        // تجهیزات خط
        public List<LineEquipmentDto>? LineEquipments { get; set; }

        // تجهیزات رنگ
        [MaxLength(200)]
        public string? EBIKeys { get; set; }
        
        [MaxLength(200)]
        public string? HeadGauger { get; set; }
        
        [MaxLength(200)]
        public string? Rollers { get; set; }

        // تجهیزات بسته‌بندی صفحه 2
        [MaxLength(200)]
        public string? PlasticCutter { get; set; }
        
        [MaxLength(200)]
        public string? ColdHandBase { get; set; }

        // نقشه تست
        public bool? IsTestMapAvailable { get; set; }
        
        [MaxLength(1000)]
        public string? TestMapNotes { get; set; }

        // بسته‌بندی
        public List<PackagingEquipmentDto>? PackagingEquipments { get; set; }

        // امضاها
        [MaxLength(100)]
        public string? PlanningExpertSignature { get; set; }
        public DateTime? PlanningExpertSignatureDate { get; set; }

        [MaxLength(100)]
        public string? QCSupervisorSignature { get; set; }
        public DateTime? QCSupervisorSignatureDate { get; set; }

        [MaxLength(100)]
        public string? DesignSupervisorSignature { get; set; }
        public DateTime? DesignSupervisorSignatureDate { get; set; }

        [MaxLength(100)]
        public string? ManagementSignature { get; set; }
        public DateTime? ManagementSignatureDate { get; set; }

        [MaxLength(100)]
        public string? PackagingManagerSignature { get; set; }
        public DateTime? PackagingManagerSignatureDate { get; set; }
    }

    public class LineEquipmentDto
    {
        [Required(ErrorMessage = "نوع تجهیز الزامی است")]
        [MaxLength(100)]
        public string EquipmentType { get; set; } = string.Empty;

        public int? Quantity { get; set; }
        public int? AvailableQuantity { get; set; }
        public DateTime? SupplyDate { get; set; }
        
        [MaxLength(500)]
        public string? Notes { get; set; }
        
        public int DisplayOrder { get; set; }
    }

    public class PackagingEquipmentDto
    {
        [Required(ErrorMessage = "نام تجهیز الزامی است")]
        [MaxLength(100)]
        public string EquipmentName { get; set; } = string.Empty;

        public int? Quantity { get; set; }
        public int? AvailableQuantity { get; set; }
        public DateTime? SupplyDate { get; set; }
        
        [MaxLength(500)]
        public string? Notes { get; set; }
        
        public int DisplayOrder { get; set; }
    }

    /// <summary>
    /// DTO برای نمایش اطلاعات فرم
    /// </summary>
    public class EquipmentControlFormResponseDto : EquipmentControlFormDto
    {
        public int Id { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
