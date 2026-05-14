using System.ComponentModel.DataAnnotations;

namespace ExamWeb_ThachHien.Models
{
    public class DiaNhac
    {
        [Key]
        public int MaDia { get; set; }

        [Required(ErrorMessage = "Tên đĩa không được bỏ trống")]
        public string TenDia { get; set; }

        [Required(ErrorMessage = "Ca sĩ không được bỏ trống")]
        public string CaSi { get; set; }

        [Required(ErrorMessage = "Giá bán không được bỏ trống")]
        [Range(0.01, 99999999,
            ErrorMessage = "Giá bán phải > 0")]
        public double GiaBan { get; set; }

        [Required(ErrorMessage = "Số lượng không được bỏ trống")]
        [Range(1, 700,
            ErrorMessage = "Số lượng từ 1 đến 700")]
        public int SoLuong { get; set; }

        public bool TrongNuoc { get; set; }
    }
}