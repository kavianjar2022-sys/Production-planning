using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductionPlanningApi.Models
{
    /// <summary>
    /// فرم کنترل موجودی تجهیزات مورد نیاز جهت تعویض خط
    /// </summary>
    public class EquipmentControlForm
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// تاریخ ایجاد فرم
        /// </summary>
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        #region اطلاعات اصلی

        /// <summary>
        /// تاریخ
        /// </summary>
        public DateTime? FormDate { get; set; }

        /// <summary>
        /// شماره استعلام
        /// </summary>
        [MaxLength(50)]
        public string? InquiryNumber { get; set; }

        /// <summary>
        /// نوع محصول (فعلی، بررسی انبار ملی، برون ملی، خط)
        /// </summary>
        [MaxLength(50)]
        public string? ProductType { get; set; }

        /// <summary>
        /// شماره خط
        /// </summary>
        [MaxLength(50)]
        public string? LineNumber { get; set; }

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
        /// نام محصول
        /// </summary>
        [MaxLength(200)]
        public string? ProductName { get; set; }

        /// <summary>
        /// مقدار سفارش
        /// </summary>
        public int? OrderQuantity { get; set; }

        #endregion

        #region تاریخ‌های کنترل

        /// <summary>
        /// کنترل در انبار
        /// </summary>
        public DateTime? WarehouseControlDate { get; set; }

        /// <summary>
        /// کنترل در راهنمایی
        /// </summary>
        public DateTime? GuidanceControlDate { get; set; }

        /// <summary>
        /// بازدید ماشین
        /// </summary>
        public DateTime? MachineInspectionDate { get; set; }

        /// <summary>
        /// تاریخ و نام
        /// </summary>
        [MaxLength(200)]
        public string? DateAndName { get; set; }

        /// <summary>
        /// روز ساخت ماشین
        /// </summary>
        public DateTime? MachineBuildDate { get; set; }

        /// <summary>
        /// کنترل سر لاین اول اول
        /// </summary>
        public DateTime? FirstLineControlFirst { get; set; }

        /// <summary>
        /// کنترل سر لاین اول دوم
        /// </summary>
        public DateTime? FirstLineControlSecond { get; set; }

        #endregion

        #region تجهیزات خط

        /// <summary>
        /// لیست تجهیزات خط
        /// </summary>
        public List<LineEquipment> LineEquipments { get; set; } = new List<LineEquipment>();

        #endregion

        #region تجهیزات رنگ (صفحه 2)

        /// <summary>
        /// کلیدهای فندار E.B.I
        /// </summary>
        [MaxLength(200)]
        public string? EBIKeys { get; set; }

        /// <summary>
        /// هد گیجر
        /// </summary>
        [MaxLength(200)]
        public string? HeadGauger { get; set; }

        /// <summary>
        /// رولت‌ها
        /// </summary>
        [MaxLength(200)]
        public string? Rollers { get; set; }

        #endregion

        #region تجهیزات بسته‌بندی

        /// <summary>
        /// کلید یا برشگر پلاستیکی بلور
        /// </summary>
        [MaxLength(200)]
        public string? PlasticCutter { get; set; }

        /// <summary>
        /// پایه سردست ور
        /// </summary>
        [MaxLength(200)]
        public string? ColdHandBase { get; set; }

        #endregion

        #region نقشه تست

        /// <summary>
        /// نقشه جهت تست کامل موجود (می‌باشد/نمی‌باشد)
        /// </summary>
        public bool? IsTestMapAvailable { get; set; }

        /// <summary>
        /// توضیحات نقشه تست
        /// </summary>
        [MaxLength(1000)]
        public string? TestMapNotes { get; set; }

        #endregion

        #region بسته‌بندی

        /// <summary>
        /// لیست تجهیزات بسته‌بندی
        /// </summary>
        public List<PackagingEquipment> PackagingEquipments { get; set; } = new List<PackagingEquipment>();

        #endregion

        #region امضاها

        /// <summary>
        /// تاریخ و امضا کارشناس برنامه ریزی
        /// </summary>
        [MaxLength(100)]
        public string? PlanningExpertSignature { get; set; }
        public DateTime? PlanningExpertSignatureDate { get; set; }

        /// <summary>
        /// امضا مسئول سرپرست QC
        /// </summary>
        [MaxLength(100)]
        public string? QCSupervisorSignature { get; set; }
        public DateTime? QCSupervisorSignatureDate { get; set; }

        /// <summary>
        /// امضا سرپرست طراحی
        /// </summary>
        [MaxLength(100)]
        public string? DesignSupervisorSignature { get; set; }
        public DateTime? DesignSupervisorSignatureDate { get; set; }

        /// <summary>
        /// امضا مدیریتی
        /// </summary>
        [MaxLength(100)]
        public string? ManagementSignature { get; set; }
        public DateTime? ManagementSignatureDate { get; set; }

        /// <summary>
        /// امضا مسئول بسته بندی
        /// </summary>
        [MaxLength(100)]
        public string? PackagingManagerSignature { get; set; }
        public DateTime? PackagingManagerSignatureDate { get; set; }

        #endregion
    }
}
