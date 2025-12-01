using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Human.Models.Entities
{
    [Table("SubProjects")]
    public class SubProject
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المشروع الفرعي مطلوب")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "يجب أن يكون الاسم بين 3 و 100 حرف")]
        public string Name { get; set; }

        [Required(ErrorMessage = "الوصف مطلوب")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "يجب أن يكون الوصف بين 10 و 1000 حرف")]
        public string Description { get; set; }

        [StringLength(500, ErrorMessage = "مسار الصورة لا يجب أن يتجاوز 500 حرف")]
        public string ImagePath { get; set; }

        public bool IsDeleted { get; set; } = false;

        // العلاقة مع المشروع الرئيسي (Many-to-One)
        [Required(ErrorMessage = "المشروع الرئيسي مطلوب")]
        public int MainProjectId { get; set; }

        [ForeignKey("MainProjectId")]
        public virtual MainProject MainProject { get; set; }
    }
}

