namespace FoodOrderSystemProject.Models
{
    public interface IOrder_detailRepository
    {
        List<Order_detail> GetAll();
        Order_detail GetById(int Order_det_id);

        int Insert(Order_detail od);
        int Update(Order_detail od);
        int Delete(int Order_det_id);
    }
}
