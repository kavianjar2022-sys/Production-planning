using System.ComponentModel.DataAnnotations;

namespace ProductionPlanningApi.DTOs
{
    /// <summary>
    /// DTO برای ایجاد/ویرایش فرم برنامه تولید
    /// </summary>
    public class ProductionFormDto
    {
        [MaxLength(50)]
        public string? FormNumber { get; set; }

        public DateTime? RevisionDate { get; set; }

        [MaxLength(10)]
        public string? RevisionNumber { get; set; }

        [MaxLength(50)]
        public string? InquiryNumber { get; set; }

        /// <summary>
        /// شناسه محصول از Product Warehouse API (اختیاری)
        /// </summary>
        public int? ProductId { get; set; }

        /// <summary>
        /// کد محصول
        /// </summary>
        [MaxLength(50)]
        public string? ProductCode { get; set; }

        [Required(ErrorMessage = "نوع محصول الزامی است")]
        public string ProductType { get; set; } = string.Empty;

        [Required(ErrorMessage = "نام محصول الزامی است")]
        [MaxLength(200)]
        public string ProductName { get; set; } = string.Empty;

        public DateTime? ProductionStartDate { get; set; }
        public DateTime? ProductionEndDate { get; set; }
        public int? QuantityPerPallet { get; set; }
        
        [MaxLength(100)]
        public string? Range { get; set; }
        
        public int? ProductionQuantity { get; set; }
        
        [MaxLength(200)]
        public string? MachineCondition { get; set; }
        
        public int? MoldCount { get; set; }
        public int? ColorCount { get; set; }
        public int? PalletCount { get; set; }
        
        [MaxLength(200)]
        public string? ProductRates { get; set; }
        
        [MaxLength(200)]
        public string? PackagePhase { get; set; }
        
        [MaxLength(100)]
        public string? PackageDiameter { get; set; }
        
        [MaxLength(100)]
        public string? TotalTemperature { get; set; }
        
        public List<DailyScheduleDto>? DailySchedules { get; set; }
        
        [MaxLength(200)]
        public string? Packaging { get; set; }
        
        [MaxLength(500)]
        public string? SpecialEquipment { get; set; }
        
        [MaxLength(500)]
        public string? ApprovedSpecifications { get; set; }
        
        [MaxLength(200)]
        public string? PreparationTime { get; set; }
        
        [MaxLength(200)]
        public string? GoodPeriod { get; set; }
        
        [MaxLength(200)]
        public string? Guidance { get; set; }
        
        [MaxLength(200)]
        public string? ColoringInspectionGuidance { get; set; }
        
        [MaxLength(100)]
        public string? BabakSignature { get; set; }
        
        public DateTime? SubmissionDate { get; set; }
        
        [MaxLength(100)]
        public string? PlanningSignature { get; set; }
        
        public DateTime? PlanningSignatureDate { get; set; }
        
        [MaxLength(100)]
        public string? QualityControlSignature { get; set; }
        
        public DateTime? QualityControlSignatureDate { get; set; }
    }

    public class DailyScheduleDto
    {
        [Required]
        [Range(1, 7)]
        public int DayNumber { get; set; }

        [MaxLength(50)]
        public string? DayName { get; set; }

        public DateTime? Date { get; set; }
        public decimal? ProductionAmount { get; set; }
        
        [MaxLength(20)]
        public string? StartTime { get; set; }
        
        [MaxLength(20)]
        public string? EndTime { get; set; }
        
        [MaxLength(500)]
        public string? Notes { get; set; }
    }

    /// <summary>
    /// DTO برای نمایش اطلاعات فرم
    /// </summary>
    public class ProductionFormResponseDto : ProductionFormDto
    {
        public int Id { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
