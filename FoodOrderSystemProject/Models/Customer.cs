using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodOrderSystemProject.Models
{
    [Table("Customer")]
    public class Customer
    {
        [Key]

        [Required]
        [Display(Name = "Customer ID")]
        public int cust_id { get; set; }


        [Required(ErrorMessage = "Customer First Name Required")]
        [Display(Name = "Customer First Name")]
        public string cust_fnm { get; set; }


        [Required(ErrorMessage = "Customer Last Name Required")]
        [Display(Name = "Customer Last Name")]
        public string cust_lnm { get; set; }


        [Required(ErrorMessage = "Shipping Address Required")]
        [Display(Name = "Customer Shipping Address")]
        public string cust_shipping_addr { get; set; }


        [Required(ErrorMessage = "Billing Address Required")]
        [Display(Name = "Customer Billing Address")]
        public string cust_billing_addr { get; set; }


        [Required(ErrorMessage = "City Required")]
        [Display(Name = "Customer City")]
        public string cust_city { get; set; }


        [Required(ErrorMessage = "Pincode Required")]
        [Display(Name = "Customer Pincode")]
        public string cust_pincode { get; set; }


        [RegularExpression(@"\d{10}", ErrorMessage = "Please enter 10 digit Mobile No.")]
        [Display(Name = "Customer Mobile")]
        public string cust_mobile { get; set; }


        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "E-mail is not valid")]
        [Display(Name = "Customer Email")]
        public string cust_email { get; set; }


        [Required(ErrorMessage = "Password Required")]
        [Display(Name = "Customer Password")]
        public string cust_pass { get; set; }

        internal static bool Checkcustomerlogin(string cust_email, string cust_pass)
        {
            throw new NotImplementedException();
        }
    }
}
    