using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductionPlanningApi.Models
{
    /// <summary>
    /// فرم اعلام قطعی زمان تعویض خط (F0203)
    /// </summary>
    public class LineChangeAnnouncementForm
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// شماره فرم (شماره منحصر به فرد این فرم)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Number { get; set; } = string.Empty;

        /// <summary>
        /// تاریخ فرم
        /// </summary>
        // `FormDate` removed from this model

        /// <summary>
        /// گیرنده (مثلاً: مدیریت محترم کاووان چهار سایی)
        /// </summary>
        [MaxLength(200)]
        public string? Addressee { get; set; }

        /// <summary>
        /// توضیحات
        /// </summary>
        [MaxLength(2000)]
        public string? Description { get; set; }

        /// <summary>
        /// امضای مسئول برنامه‌ریزی تولید
        /// </summary>
        [MaxLength(200)]
        public string? PlanningManagerSignature { get; set; }

        /// <summary>
        /// دستور مدیریت محترم کارخانه
        /// </summary>
        [MaxLength(200)]
        public string? FactoryManagerSignature { get; set; }

        /// <summary>
        /// جزئیات تعویض خط‌ها (ردیف‌های جدول)
        /// </summary>
        public ICollection<LineChangeDetail> LineChangeDetails { get; set; } = new List<LineChangeDetail>();
    }
}
