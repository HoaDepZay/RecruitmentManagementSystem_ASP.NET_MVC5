using System.ComponentModel.DataAnnotations;

namespace RMS.BLL.DTOs
{
    public class CategoryItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int JobCount { get; set; }
        public int AlertCount { get; set; }
        public int SubCategoryCount { get; set; }
    }

    public class SubCategoryItemDto
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int JobCount { get; set; }
        public int AlertCount { get; set; }
    }

    public class SaveSubCategoryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục cha.")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tên chuyên môn (Sub-category) không được để trống.")]
        [MaxLength(120, ErrorMessage = "Tên Sub-category tối đa 120 ký tự.")]
        public string Name { get; set; }

        [MaxLength(500, ErrorMessage = "Mô tả tối đa 500 ký tự.")]
        public string Description { get; set; }
    }

    public class SaveCategoryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống.")]
        [MaxLength(100, ErrorMessage = "Tên danh mục tối đa 100 ký tự.")]
        public string Name { get; set; }

        [MaxLength(500, ErrorMessage = "Mô tả tối đa 500 ký tự.")]
        public string Description { get; set; }
    }
}
