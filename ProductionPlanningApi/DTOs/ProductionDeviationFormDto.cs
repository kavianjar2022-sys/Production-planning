using System.ComponentModel.DataAnnotations;

namespace ProductionPlanningApi.DTOs
{
    /// <summary>
    /// DTO برای فرم انحراف برنامه ریزی تولید (F0205)
    /// </summary>
    public class ProductionDeviationFormDto
    {
        public int? Id { get; set; }

        /// <summary>
        /// شماره فرم
        /// </summary>
        [MaxLength(50)]
        public string? Number { get; set; }

        /// <summary>
        /// تاریخ فرم
        /// </summary>
        [Required(ErrorMessage = "تاریخ فرم الزامی است")]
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
        /// جزئیات انحراف تولید
        /// </summary>
        public List<ProductionDeviationDetailDto> ProductionDeviationDetails { get; set; } = new List<ProductionDeviationDetailDto>();
    }

    /// <summary>
    /// DTO برای جزئیات انحراف تولید
    /// </summary>
    public class ProductionDeviationDetailDto
    {
        public int? Id { get; set; }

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
        /// کد محصول
        /// </summary>
        [MaxLength(50)]
        public string? ProductCode { get; set; }

        /// <summary>
        /// شناسه محصول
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
