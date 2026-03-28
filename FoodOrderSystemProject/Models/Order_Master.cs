using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodOrderSystemProject.Models
{
    [Table("Order_Master")]
    public class Order_Master
    {
        [Key]

        [Required]
        [Display(Name = "Order ID")]
        public int Order_id { get; set; }


        [Required]
        [Display(Name = "Customer ID")]
        public int cust_id { get; set; }


        [Required(ErrorMessage = "Start date and time cannot be empty")]
        [Display(Name = "Date")]
        public DateTime date { get; set; }


        [Required(ErrorMessage = "Total Required")]
        [Display(Name = "Total")]
        public int total { get; set; }


        [Required(ErrorMessage = "GST Required")]
        [Display(Name = "GST")]
        public float gst { get; set; }


        [Required(ErrorMessage = "Grand Total Required")]
        [Display(Name = "Grand Total")]
        public float grandtot { get; set; }        
    }
}
