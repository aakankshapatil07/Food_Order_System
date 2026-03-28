namespace FoodOrderSystemProject.Models
{
    public interface IreceiptRepository
    {
        List<receipt> GetAll();
        receipt GetById(int rec_id);

        int Insert(receipt r);
        int Update(receipt r);
        int Delete(int rec_id);
    }
}
