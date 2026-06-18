using System.ComponentModel.DataAnnotations;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Models.ViewModels
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Địa chỉ nhận hàng là bắt buộc.")]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phương thức thanh toán là bắt buộc.")]
        public string PaymentMethod { get; set; } = string.Empty; // "CashOnDelivery", "BankTransfer", "CreditCard"
    }
}
