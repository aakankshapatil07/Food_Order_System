using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodOrderSystemProject.Models
{
    [Table("Order_detail")]
    public class Order_detail
    {
        [Key]
        
        [Required]
        [Display(Name = "Order Detail ID")]
        public int Order_det_id { get; set; }


        [Required]
        [Display(Name = "Order ID")]
        public int Order_id { get; set; }


        [Required]
        [Display(Name = "Food ID")]
        public int food_id { get; set; }


        [Required(ErrorMessage = "Rate Required")]
        [Display(Name = "Rate")]
        public int rate { get; set; }


        [Required(ErrorMessage = "Quantity Required")]
        [Display(Name = "Quantity")]
        public int qty { get; set; }


        [Required(ErrorMessage = "Amount Required")]
        [Display(Name = "Amount")]
        public int amt { get; set; }

    }
}
