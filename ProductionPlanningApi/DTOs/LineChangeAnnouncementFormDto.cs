using System.ComponentModel.DataAnnotations;

namespace ProductionPlanningApi.DTOs
{
    /// <summary>
    /// DTO برای فرم اعلام تعویض خط (F0203)
    /// </summary>
    public class LineChangeAnnouncementFormDto
    {
        public int? Id { get; set; }

        /// <summary>
        /// شماره فرم
        /// </summary>
        [Required(ErrorMessage = "شماره فرم الزامی است")]
        [MaxLength(50)]
        public string Number { get; set; } = string.Empty;


        /// <summary>
        /// گیرنده
        /// </summary>
        [MaxLength(200)]
        public string? Addressee { get; set; }

        /// <summary>
        /// توضیحات
        /// </summary>
        [MaxLength(2000)]
        public string? Description { get; set; }

        /// <summary>
        /// امضای مسئول برنامه‌ریزی
        /// </summary>
        [MaxLength(200)]
        public string? PlanningManagerSignature { get; set; }

        /// <summary>
        /// دستور مدیریت محترم کارخانه
        /// </summary>
        [MaxLength(200)]
        public string? FactoryManagerSignature { get; set; }

        /// <summary>
        /// جزئیات تعویض خط‌ها
        /// </summary>
        public List<LineChangeDetailDto> LineChangeDetails { get; set; } = new List<LineChangeDetailDto>();
    }

    /// <summary>
    /// DTO برای جزئیات تعویض خط
    /// </summary>
    public class LineChangeDetailDto
    {
        public int? Id { get; set; }

        /// <summary>
        /// شماره خط
        /// </summary>
        [Required(ErrorMessage = "شماره خط الزامی است")]
        [MaxLength(50)]
        public string LineNumber { get; set; } = string.Empty;

        /// <summary>
        /// نام محصول فعلی
        /// </summary>
        [MaxLength(200)]
        public string? CurrentProductName { get; set; }

        /// <summary>
        /// کد محصول فعلی
        /// </summary>
        [MaxLength(50)]
        public string? CurrentProductCode { get; set; }

        /// <summary>
        /// شناسه محصول فعلی
        /// </summary>
        public int? CurrentProductId { get; set; }

        /// <summary>
        /// نام محصول بعدی
        /// </summary>
        [MaxLength(200)]
        public string? NextProductName { get; set; }

        /// <summary>
        /// کد محصول بعدی
        /// </summary>
        [MaxLength(50)]
        public string? NextProductCode { get; set; }

        /// <summary>
        /// شناسه محصول بعدی
        /// </summary>
        public int? NextProductId { get; set; }

        /// <summary>
        /// میانگین تولید در هر شیفت
        /// </summary>
        public int? AverageProductionPerShift { get; set; }

        /// <summary>
        /// مانده تولید
        /// </summary>
        public int? RemainingProduction { get; set; }

        /// <summary>
        /// تاریخ تعویض خط
        /// </summary>
        public DateTime? LineChangeDate { get; set; }

        /// <summary>
        /// ساعت تعویض خط (مثال: "08:00" یا "14:30")
        /// </summary>
        [MaxLength(20)]
        public string? LineChangeTime { get; set; }

        /// <summary>
        /// ترتیب نمایش
        /// </summary>
        public int DisplayOrder { get; set; }
    }
}
