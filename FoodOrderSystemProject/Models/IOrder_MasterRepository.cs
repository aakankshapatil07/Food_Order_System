namespace FoodOrderSystemProject.Models
{
    public interface IOrder_MasterRepository
    {
        List<Order_Master> GetAll();
        Order_Master GetById(int Order_id);

        int Insert(Order_Master om);
        int Update(Order_Master om);
        int Delete(int Order_id);
    }
}
