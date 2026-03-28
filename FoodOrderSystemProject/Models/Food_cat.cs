using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodOrderSystemProject.Models
{
    [Table("Food_cat")]

    public class Food_cat
    {
        [Key]

        [Required]
        [Display(Name ="Category ID")]
        public int cat_id { get; set; }


        [Required(ErrorMessage = "Name Required")]
        [Display(Name = "Category Name")]
        public string cat_nm { get; set; }
    }
}
