using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductionPlanningApi.Models
{
    /// <summary>
    /// جزئیات انحراف برنامه ریزی تولید
    /// </summary>
    public class ProductionDeviationDetail
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// کلید خارجی به فرم انحراف تولید
        /// </summary>
        [Required]
        public int ProductionDeviationFormId { get; set; }

        [ForeignKey("ProductionDeviationFormId")]
        public ProductionDeviationForm? ProductionDeviationForm { get; set; }

        /// <summary>
        /// شماره برنامه تولید
        /// </summary>
        [MaxLength(50)]
        public string? ProductionPlanNumber { get; set; }

        /// <summary>
        /// نام محصول
        /// </summary>
        [MaxLength(200)]
        public string? ProductName { get; set; }

        /// <summary>
        /// کد محصول (اختیاری)
        /// </summary>
        [MaxLength(50)]
        public string? ProductCode { get; set; }

        /// <summary>
        /// شناسه محصول از Product Warehouse API (اختیاری)
        /// </summary>
        public int? ProductId { get; set; }

        /// <summary>
        /// شماره خط
        /// </summary>
        [MaxLength(50)]
        public string? LineNumber { get; set; }

        /// <summary>
        /// تعداد اسمی
        /// </summary>
        public int? NominalQuantity { get; set; }

        /// <summary>
        /// تعداد انحراف از برنامه تعداد تولید قطعی شده
        /// </summary>
        public int? DeviationFromConfirmedProduction { get; set; }

        /// <summary>
        /// علل انحراف
        /// </summary>
        [MaxLength(500)]
        public string? DeviationReasons { get; set; }

        /// <summary>
        /// تعداد روز برنامه
        /// </summary>
        public int? PlannedDays { get; set; }

        /// <summary>
        /// تعداد روز واقعی تولید
        /// </summary>
        public int? ActualProductionDays { get; set; }

        /// <summary>
        /// تعداد انحراف از برنامه تعداد روز واقعی تولید
        /// </summary>
        public int? DeviationFromPlannedDays { get; set; }

        /// <summary>
        /// ترتیب نمایش
        /// </summary>
        public int DisplayOrder { get; set; }
    }
}
