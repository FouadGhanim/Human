using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Human.Models.Entities
{
    [Table("MainProjects")]
    public class MainProject
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المشروع/الحملة مطلوب")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "يجب أن يكون الاسم بين 3 و 100 حرف")]
        public string Name { get; set; }

        [Required(ErrorMessage = "الوصف مطلوب")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "يجب أن يكون الوصف بين 10 و 2000 حرف")]
        public string Description { get; set; }

        [Required(ErrorMessage = "تاريخ البدء مطلوب")]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required(ErrorMessage = "النوع مطلوب")]
        [StringLength(20, ErrorMessage = "النوع لا يجب أن يتجاوز 20 حرف")]
        public string Type { get; set; } // مشروع أو حملة

        [Range(0, double.MaxValue, ErrorMessage = "سعر السهم يجب أن يكون قيمة موجبة")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? SharePrice { get; set; }

        [StringLength(500, ErrorMessage = "مسار الصورة لا يجب أن يتجاوز 500 حرف")]
        public string ImagePath { get; set; }

        [Required(ErrorMessage = "حالة المشروع/الحملة مطلوبة")]
        [StringLength(20, ErrorMessage = "الحالة لا يجب أن تتجاوز 20 حرف")]
        public string Status { get; set; } // جاري أو متوقف

        // العلاقة مع المشاريع الفرعية (One-to-Many)
        public virtual ICollection<SubProject> SubProjects { get; set; }

        public bool IsDeleted { get; set; } = false;

    }
}

