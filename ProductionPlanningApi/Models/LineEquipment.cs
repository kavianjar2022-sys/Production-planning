using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductionPlanningApi.Models
{
    /// <summary>
    /// تجهیزات خط (قالب، پلاستیک، کاپیونرت و ...)
    /// </summary>
    public class LineEquipment
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// کلید خارجی به فرم کنترل تجهیزات
        /// </summary>
        [Required]
        public int EquipmentControlFormId { get; set; }

        [ForeignKey("EquipmentControlFormId")]
        public EquipmentControlForm? EquipmentControlForm { get; set; }

        /// <summary>
        /// نوع تجهیز (قالب، پلاستیک، کاپیونرت، بلوموس، فیلر، اتیکت، کارتن، کارتنر، بخال، استریل)
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string EquipmentType { get; set; } = string.Empty;

        /// <summary>
        /// تعداد
        /// </summary>
        public int? Quantity { get; set; }

        /// <summary>
        /// تعداد موجود
        /// </summary>
        public int? AvailableQuantity { get; set; }

        /// <summary>
        /// تاریخ تامین
        /// </summary>
        public DateTime? SupplyDate { get; set; }

        /// <summary>
        /// توضیحات
        /// </summary>
        [MaxLength(500)]
        public string? Notes { get; set; }

        /// <summary>
        /// ترتیب نمایش
        /// </summary>
        public int DisplayOrder { get; set; }
    }
}
