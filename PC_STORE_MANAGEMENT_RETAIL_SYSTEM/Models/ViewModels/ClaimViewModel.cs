using System.ComponentModel.DataAnnotations;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Models.ViewModels
{
    public class ClaimViewModel
    {
        [Required(ErrorMessage = "Số Serial là bắt buộc.")]
        public string SerialNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mô tả chi tiết lỗi là bắt buộc.")]
        [MinLength(10, ErrorMessage = "Mô tả lỗi phải dài ít nhất 10 ký tự.")]
        public string Description { get; set; } = string.Empty;
    }
}
