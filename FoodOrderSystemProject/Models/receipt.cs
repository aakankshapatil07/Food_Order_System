using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodOrderSystemProject.Models
{
    [Table("receipt")]
    public class receipt
    {
        [Key]

        [Required]
        [Display(Name = "Receipt ID")]
        public int rec_id { get; set; }


        [Required]
        [Display(Name = "Order ID")]
        public int Order_id { get; set; }


        [Required(ErrorMessage = "Start date and time cannot be empty")]
        [Display(Name = "Receipt Date")]
        public DateTime rec_date { get; set; }


        [Required(ErrorMessage = "Cart Amount Required")]
        [Display(Name = "Cart Amount")]
        public int cart_amt { get; set; }

        public List<Food_master> OrderDetails { get; set; }

    }
}
