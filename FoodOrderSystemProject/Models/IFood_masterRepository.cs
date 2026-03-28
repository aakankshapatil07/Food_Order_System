namespace FoodOrderSystemProject.Models
{
    public interface IFood_masterRepository
    {
        List<Food_master> GetAll();
        Food_master GetById(int food_id);

        int Insert(Food_master fm);
        int Update(Food_master fm);
        int Delete(int food_id);
    }
}
