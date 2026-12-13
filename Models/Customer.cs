using System.ComponentModel.DataAnnotations;
namespace CustomerManagement.Models
{

    public class Customer
    {

        public int Id{get;set;}

        [Required(ErrorMessage = "وارد کردن نام اجباری است")]
        [StringLength(50, ErrorMessage="تعداد کاراکتر نباید بیشتر از 50 باشد")]
        public string Name{get;set;}=string.Empty;

        [Required(ErrorMessage = "وارد کردن نام خانوادگی اجباری است")]
        [StringLength(50, ErrorMessage="تعداد کاراکتر نباید بیشتر از 50 باشد")]
        public string Family{get;set;}=string.Empty;

        [Required(ErrorMessage = "وارد کردن شماره موبایل اجباری است")]
        [StringLength(15, ErrorMessage="تعداد کاراکتر نباید بیشتر از 15 باشد")]
        public string Mobile{get;set;}=string.Empty;

        [Required(ErrorMessage = "وارد کردن ایمیل اجباری است")]
        [EmailAddress(ErrorMessage = "فرمت ایمیل به درستی وارد کنید")]
        public string Email{get;set;} = string.Empty;



    }
}
