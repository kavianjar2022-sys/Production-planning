using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductionPlanningApi.Models
{
    /// <summary>
    /// فرم برنامه عملیاتی تولید
    /// </summary>
    public class ProductionForm
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// تاریخ ایجاد فرم
        /// </summary>
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        /// <summary>
        /// شماره استعلام
        /// </summary>
        [MaxLength(50)]
        public string? InquiryNumber { get; set; }

        #region بخش اطلاعات محصول
        
        /// <summary>
        /// شناسه محصول از Product Warehouse API (اختیاری)
        /// </summary>
        public int? ProductId { get; set; }

        /// <summary>
        /// کد محصول
        /// </summary>
        [MaxLength(50)]
        public string? ProductCode { get; set; }

        /// <summary>
        /// نوع محصول (صنعتی یا غیر صنعتی)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string ProductType { get; set; } = string.Empty; // "صنعتی" یا "غیر صنعتی"

        /// <summary>
        /// نام محصول
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string ProductName { get; set; } = string.Empty;

        /// <summary>
        /// تاریخ شروع تولید
        /// </summary>
        public DateTime? ProductionStartDate { get; set; }

        /// <summary>
        /// تاریخ پایان تولید
        /// </summary>
        public DateTime? ProductionEndDate { get; set; }

        /// <summary>
        /// تعداد در پالت
        /// </summary>
        public int? QuantityPerPallet { get; set; }

        /// <summary>
        /// دامنه
        /// </summary>
        [MaxLength(100)]
        public string? Range { get; set; }

        /// <summary>
        /// تعداد تولید
        /// </summary>
        public int? ProductionQuantity { get; set; }

        #endregion

        #region بخش ماشین
        
        /// <summary>
        /// شرایط ماشین
        /// </summary>
        [MaxLength(200)]
        public string? MachineCondition { get; set; }

        /// <summary>
        /// تعداد قالب
        /// </summary>
        public int? MoldCount { get; set; }

        /// <summary>
        /// تعداد رنگ
        /// </summary>
        public int? ColorCount { get; set; }

        /// <summary>
        /// تعداد پالتچر
        /// </summary>
        public int? PalletCount { get; set; }

        #endregion

        #region وزن محصول
        
        /// <summary>
        /// نرخای محصول
        /// </summary>
        [MaxLength(200)]
        public string? ProductRates { get; set; }

        /// <summary>
        /// فاز بسته محصول
        /// </summary>
        [MaxLength(200)]
        public string? PackagePhase { get; set; }

        /// <summary>
        /// قطر بسته محصول
        /// </summary>
        [MaxLength(100)]
        public string? PackageDiameter { get; set; }

        #endregion

        /// <summary>
        /// دمای کلی
        /// </summary>
        [MaxLength(100)]
        public string? TotalTemperature { get; set; }

        /// <summary>
        /// برنامه ریزی روزانه در هفته
        /// </summary>
        public List<DailySchedule> DailySchedules { get; set; } = new List<DailySchedule>();

        /// <summary>
        /// کاوه (نوع بسته بندی و مقدار)
        /// </summary>
        [MaxLength(200)]
        public string? Packaging { get; set; }

        /// <summary>
        /// ادوات خاص دستگاه
        /// </summary>
        [MaxLength(500)]
        public string? SpecialEquipment { get; set; }

        /// <summary>
        /// مدیریت تایید شده
        /// </summary>
        [MaxLength(500)]
        public string? ApprovedSpecifications { get; set; }

        #region توصیه‌های تکمیلی
        
        /// <summary>
        /// زمان سطح آماده‌سازی
        /// </summary>
        [MaxLength(200)]
        public string? PreparationTime { get; set; }

        /// <summary>
        /// دوره خوبی پریل
        /// </summary>
        [MaxLength(200)]
        public string? GoodPeriod { get; set; }

        /// <summary>
        /// راهنمای طور
        /// </summary>
        [MaxLength(200)]
        public string? Guidance { get; set; }

        /// <summary>
        /// راهنمای رنگامیزی و بازرسی
        /// </summary>
        [MaxLength(200)]
        public string? ColoringInspectionGuidance { get; set; }

        #endregion

        #region امضاها
        
        /// <summary>
        /// امضا و مهر: بابک
        /// </summary>
        [MaxLength(100)]
        public string? BabakSignature { get; set; }

        /// <summary>
        /// تاریخ تسلیم
        /// </summary>
        public DateTime? SubmissionDate { get; set; }

        /// <summary>
        /// تاریخ و امضا برنامه ریزی
        /// </summary>
        [MaxLength(100)]
        public string? PlanningSignature { get; set; }

        public DateTime? PlanningSignatureDate { get; set; }

        /// <summary>
        /// کنترل کیفیت امضا
        /// </summary>
        [MaxLength(100)]
        public string? QualityControlSignature { get; set; }

        public DateTime? QualityControlSignatureDate { get; set; }

        #endregion
    }
}
