using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductionPlanningApi.Models
{
    /// <summary>
    /// برنامه‌ریزی روزانه (هر روز از هفته)
    /// </summary>
    public class DailySchedule
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// کلید خارجی به فرم تولید
        /// </summary>
        [Required]
        public int ProductionFormId { get; set; }

        [ForeignKey("ProductionFormId")]
        public ProductionForm? ProductionForm { get; set; }

        /// <summary>
        /// شماره روز (1=شنبه، 2=یکشنبه، ... 7=جمعه)
        /// </summary>
        [Required]
        [Range(1, 7)]
        public int DayNumber { get; set; }

        /// <summary>
        /// نام روز (شنبه، یکشنبه، دوشنبه و ...)
        /// </summary>
        [MaxLength(50)]
        public string? DayName { get; set; }

        /// <summary>
        /// تاریخ روز به صورت شمسی یا میلادی
        /// </summary>
        public DateTime? Date { get; set; }

        /// <summary>
        /// میزان تولید (حجم یا تعداد)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? ProductionAmount { get; set; }

        /// <summary>
        /// ساعت شروع تولید
        /// </summary>
        [MaxLength(20)]
        public string? StartTime { get; set; }

        /// <summary>
        /// ساعت پایان تولید
        /// </summary>
        [MaxLength(20)]
        public string? EndTime { get; set; }

        /// <summary>
        /// یادداشت‌های اضافی
        /// </summary>
        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}
