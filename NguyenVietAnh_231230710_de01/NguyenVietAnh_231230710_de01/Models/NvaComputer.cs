using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NguyenVietAnh_231230710_de01.Models
{
    [Table("NvaComputer")]
    public class NvaComputer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long nvaComId { get; set; }
        [Display(Name = "Tên máy tính")]
        public string nvaComName { get; set; }
        [Range(100,5000, ErrorMessage = "Giá phải là số và trong khoảng 100 đến 5000")]
        [Display(Name = "Giá máy tính")]
        public decimal nvaComPrice { get; set; }
        [RegularExpression(@".*\.(jpg|png|gif|tiff)$", ErrorMessage = "Đường dẫn hình ảnh không hợp lệ")]
        [Display(Name = "Hình ảnh máy tính")]
        public string nvaComImage { get; set; }
        [Display(Name = "Trạng thái máy tính")]
        public bool nvaComStatus { get; set; }

    }
}
