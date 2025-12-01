using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Human.Models.Entities
{
    [Table("Contacts")]
    public class Contact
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

        [Required(ErrorMessage = "نوع التواصل مطلوب")]
        [StringLength(20, ErrorMessage = "نوع التواصل لا يجب أن يتجاوز 20 حرف")]
        public string ContactType { get; set; } // شكاوي أو اقتراحات

        [Required(ErrorMessage = "رقم التلفون مطلوب")]
        [RegularExpression(@"^01[0-9]{9}$", ErrorMessage = "رقم التلفون يجب أن يبدأ بـ 01 ويحتوي على 11 رقماً")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "موضوع التواصل مطلوب")]
        [StringLength(500, ErrorMessage = "الموضوع لا يجب أن يتجاوز 500 حرف")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "الرسالة مطلوبة")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "يجب أن تكون الرسالة بين 10 و 2000 حرف")]
        public string Message { get; set; }

        [Required(ErrorMessage = "حالة التواصل مطلوبة")]
        [StringLength(20, ErrorMessage = "حالة التواصل لا يجب أن تتجاوز 20 حرف")]
        public string Status { get; set; }

        public DateTime ContactDate { get; set; } = DateTime.Now;

        public bool IsDeleted { get; set; } = false;
    }
}

