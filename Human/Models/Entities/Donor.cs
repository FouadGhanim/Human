using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Human.Models.Entities
{
    [Table("Donors")]
    public class Donor
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المتبرع مطلوب")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "يجب أن يكون اسم المتبرع بين 3 و 100 حرف")]
        public string Name { get; set; }

        [Required(ErrorMessage = "العنوان مطلوب")]
        [StringLength(200, ErrorMessage = "العنوان لا يجب أن يتجاوز 200 حرف")]
        public string Address { get; set; }

        [Required(ErrorMessage = "رقم التلفون مطلوب")]
        [RegularExpression(@"^01[0-9]{9}$", ErrorMessage = "رقم التلفون يجب أن يبدأ بـ 01 ويحتوي على 11 رقماً")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "تاريخ التبرع مطلوب")]
        public DateTime DonationDate { get; set; }

        [Required(ErrorMessage = "مبلغ التبرع مطلوب")]
        [Range(1, double.MaxValue, ErrorMessage = "مبلغ التبرع يجب أن يكون أكبر من صفر")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DonationAmount { get; set; }

        [Required(ErrorMessage = "طريقة التبرع مطلوبة")]
        [StringLength(50, ErrorMessage = "طريقة التبرع لا يجب أن تتجاوز 50 حرف")]
        public string DonationMethod { get; set; }

        [Required(ErrorMessage = "نوع التبرع مطلوب")]
        [StringLength(20, ErrorMessage = "نوع التبرع لا يجب أن يتجاوز 20 حرف")]
        public string DonationType { get; set; } // مشروع أو حملة

        [Required(ErrorMessage = "حالة التبرع مطلوبة")]
        [StringLength(20, ErrorMessage = "حالة التبرع لا يجب أن تتجاوز 20 حرف")]
        public string Status { get; set; }

        [StringLength(100, ErrorMessage = "اسم المشروع/الحملة لا يجب أن يتجاوز 100 حرف")]
        public string ProjectCampaignName { get; set; }

        public bool IsDeleted { get; set; } = false;

    }
}

