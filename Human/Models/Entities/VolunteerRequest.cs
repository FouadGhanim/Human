using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Human.Models.Entities
{
    [Table("VolunteerRequests")]
    public class VolunteerRequest
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "الاسم مطلوب")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "يجب أن يكون الاسم بين 3 و 100 حرف")]
        public string Name { get; set; }

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
        [StringLength(100, ErrorMessage = "البريد الإلكتروني لا يجب أن يتجاوز 100 حرف")]
        public string Email { get; set; }

        [Required(ErrorMessage = "العنوان مطلوب")]
        [StringLength(200, ErrorMessage = "العنوان لا يجب أن يتجاوز 200 حرف")]
        public string Address { get; set; }

        [Required(ErrorMessage = "رقم الموبايل مطلوب")]
        [RegularExpression(@"^01[0-9]{9}$", ErrorMessage = "رقم الموبايل يجب أن يبدأ بـ 01 ويحتوي على 11 رقماً")]
        public string MobileNumber { get; set; }

        [Required(ErrorMessage = "ساعات التطوع المتاحة مطلوبة")]
        [Range(0, 168, ErrorMessage = "ساعات التطوع يجب أن تكون بين 0 و 168 ساعة")]
        public int AvailableHours { get; set; }

        [StringLength(500, ErrorMessage = "المهارات لا يجب أن تتجاوز 500 حرف")]
        public string Skills { get; set; }

        [Required(ErrorMessage = "الكلية/الوظيفة مطلوبة")]
        [StringLength(100, ErrorMessage = "الكلية/الوظيفة لا يجب أن تتجاوز 100 حرف")]
        public string CollegeOrJob { get; set; }

        [Required(ErrorMessage = "حالة الطلب مطلوبة")]
        [StringLength(20, ErrorMessage = "حالة الطلب لا يجب أن تتجاوز 20 حرف")]
        public string Status { get; set; } // مقبول أو مرفوض

        public bool IsDeleted { get; set; } = false;

        public DateTime RequestDate { get; set; } = DateTime.Now;
    }
}

