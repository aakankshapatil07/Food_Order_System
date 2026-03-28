using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodOrderSystemProject.Models
{
    [Table("Food_master")]
    public class Food_master
    {
        [Key] 

        [Required]
        [Display(Name ="Food ID")]
        public int food_id { get; set; }


        [Required]
        [Display(Name = "Category ID")]
        public int cat_id { get; set; }


        [Required(ErrorMessage = "Name Required")]
        [Display(Name ="Food Name")]
        public string food_nm{ get; set; }


        [Required(ErrorMessage = "Type Required")]
        [Display(Name = "Food Type")]
        public string food_type { get; set; }


        [Required(ErrorMessage = "Rate Required")]
        [Display(Name = "Rate")]
        public int rate { get; set; }


        [Required(ErrorMessage = "Quantity Required")]
        [Display(Name = "Quantity")]
        public int qty{ get; set; }


        [Required(ErrorMessage = "Ingredients Required")]
        [Display(Name = "Ingredients")]
        public string ingredients { get; set; }


        [Display(Name = "Photo")]
        public string photo { get; set; }

    }
}
