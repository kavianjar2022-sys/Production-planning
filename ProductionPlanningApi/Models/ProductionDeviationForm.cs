using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductionPlanningApi.Models
{
    /// <summary>
    /// فرم انحراف برنامه ریزی تولید (F0205)
    /// </summary>
    public class ProductionDeviationForm
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// شماره فرم (شماره منحصر به فرد)
        /// </summary>
        [MaxLength(50)]
        public string? Number { get; set; }

        /// <summary>
        /// تاریخ فرم
        /// </summary>
        [Required]
        public DateTime FormDate { get; set; }

        /// <summary>
        /// توضیحات
        /// </summary>
        [MaxLength(2000)]
        public string? Description { get; set; }

        /// <summary>
        /// امضا کارشناس برنامه ریزی
        /// </summary>
        [MaxLength(200)]
        public string? PlanningExpertSignature { get; set; }

        /// <summary>
        /// امضا مدیریت کارخانه
        /// </summary>
        [MaxLength(200)]
        public string? FactoryManagementSignature { get; set; }

        /// <summary>
        /// جزئیات انحراف تولید (ردیف‌های جدول)
        /// </summary>
        public ICollection<ProductionDeviationDetail> ProductionDeviationDetails { get; set; } = new List<ProductionDeviationDetail>();
    }
}
