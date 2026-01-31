using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductionPlanningApi.Models
{
    /// <summary>
    /// جزئیات تعویض خط
    /// </summary>
    public class LineChangeDetail
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// کلید خارجی به فرم اعلام تعویض خط
        /// </summary>
        [Required]
        public int LineChangeAnnouncementFormId { get; set; }

        [ForeignKey("LineChangeAnnouncementFormId")]
        public LineChangeAnnouncementForm? LineChangeAnnouncementForm { get; set; }

        /// <summary>
        /// شماره خط
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string LineNumber { get; set; } = string.Empty;

        /// <summary>
        /// نام محصول فعلی
        /// </summary>
        [MaxLength(200)]
        public string? CurrentProductName { get; set; }

        /// <summary>
        /// کد محصول فعلی (اختیاری)
        /// </summary>
        [MaxLength(50)]
        public string? CurrentProductCode { get; set; }

        /// <summary>
        /// شناسه محصول فعلی از Product Warehouse API (اختیاری)
        /// </summary>
        public int? CurrentProductId { get; set; }

        /// <summary>
        /// نام محصول بعدی
        /// </summary>
        [MaxLength(200)]
        public string? NextProductName { get; set; }

        /// <summary>
        /// کد محصول بعدی (اختیاری)
        /// </summary>
        [MaxLength(50)]
        public string? NextProductCode { get; set; }

        /// <summary>
        /// شناسه محصول بعدی از Product Warehouse API (اختیاری)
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
        /// ساعت تعویض خط
        /// </summary>
        [MaxLength(20)]
        public string? LineChangeTime { get; set; }

        /// <summary>
        /// ترتیب نمایش
        /// </summary>
        public int DisplayOrder { get; set; }
    }
}
