using System.ComponentModel.DataAnnotations;
namespace CustomerManagement.Models
{

    public class Customer
    {

        public int Id{get;set;}

        [Required(ErrorMessage = "")]
        [StringLength(50)]
        public string Name{get;set;}=string.Empty;

        [Required(ErrorMessage = "")]
        [StringLength(50)]
        public string Family{get;set;}=string.Empty;

        [Required(ErrorMessage = "")]
        [StringLength(15)]
        public string Mobile{get;set;}=string.Empty;

        [Required(ErrorMessage = "")]
        [EmailAddress(ErrorMessage = "")]
        public string Email{get;set;} = string.Empty;



    }
}
