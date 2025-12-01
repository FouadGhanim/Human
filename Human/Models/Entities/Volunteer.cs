using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Human.Models.Entities
{
    [Table("Volunteers")]
    public class Volunteer
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المتطوع مطلوب")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "يجب أن يكون اسم المتطوع بين 3 و 100 حرف")]
        public string Name { get; set; }

        [Required(ErrorMessage = "العنوان مطلوب")]
        [StringLength(200, ErrorMessage = "العنوان لا يجب أن يتجاوز 200 حرف")]
        public string Address { get; set; }

        [Required(ErrorMessage = "رقم الموبايل مطلوب")]
       [RegularExpression(@"^01[0-9]{9}$", ErrorMessage = "رقم الموبايل يجب أن يبدأ بـ 01 ويحتوي على 11 رقماً")]
        public string MobileNumber { get; set; }

        [Required(ErrorMessage = "ساعات التطوع مطلوبة")]
        [Range(0, int.MaxValue, ErrorMessage = "ساعات التطوع يجب أن تكون قيمة موجبة")]
        public int VolunteerHours { get; set; }

        [Required(ErrorMessage = "نوع التطوع مطلوب")]
        [StringLength(20, ErrorMessage = "نوع التطوع لا يجب أن يتجاوز 20 حرف")]
        public string VolunteerType { get; set; } // مشروع أو حملة

        [Required(ErrorMessage = "حالة المتطوع مطلوبة")]
        [StringLength(20, ErrorMessage = "حالة المتطوع لا يجب أن تتجاوز 20 حرف")]
        public string Status { get; set; } // نشط أو منقطع

        [StringLength(100, ErrorMessage = "اسم المشروع/الحملة لا يجب أن يتجاوز 100 حرف")]
        public string ProjectCampaignName { get; set; }

        public bool IsDeleted { get; set; } = false;




    }
}

