namespace FoodOrderSystemProject.Models
{
    public interface IFood_catRepository
    {
        List<Food_cat> GetAll();
        Food_cat GetById(int cat);

        int Insert(Food_cat fc);
        int Update(Food_cat fc);
        int Delete(int cat);
    }
}

