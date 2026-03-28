namespace FoodOrderSystemProject.Models
{
    public interface ICustomerRepository
    {
        List<Customer> GetAll();
        Customer GetById(int cust_id);

        int Insert(Customer c);
        int Update(Customer c);
        int Delete(int cust_id);
    }
    
}

