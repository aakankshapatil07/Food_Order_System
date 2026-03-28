using Microsoft.Data.SqlClient;

namespace FoodOrderSystemProject.Models
{
    public class CustomerRepository : ICustomerRepository
    {
        SqlConnection cn;
        SqlCommand cmd;
        SqlDataReader dr;
        public void openConnection()
        {
            cn = new SqlConnection();
            cn.ConnectionString = "Data Source=DESKTOP-3CDLB9B\\SQLEXPRESS;Initial Catalog=FoodOrderSystemDB;Integrated Security=True;TrustServerCertificate=True";
            cn.Open();
        }

        public int Delete(int cust_id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "delete from Customer where cust_id=@cust_id";
            cmd.Parameters.AddWithValue("@cust_id", cust_id);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public List<Customer> GetAll()
        {
            openConnection();
            List<Customer> list = new List<Customer>();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Customer";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Customer c = new Customer();
                c.cust_id = Convert.ToInt32(dr[0]);
                c.cust_fnm = Convert.ToString(dr[1]);
                c.cust_lnm = Convert.ToString(dr[2]);
                c.cust_shipping_addr = Convert.ToString(dr[3]);
                c.cust_billing_addr = Convert.ToString(dr[4]);
                c.cust_city = Convert.ToString(dr[5]);
                c.cust_pincode = Convert.ToString(dr[6]);
                c.cust_mobile = Convert.ToString(dr[7]);
                c.cust_email = Convert.ToString(dr[8]);
                c.cust_pass = Convert.ToString(dr[9]);
                list.Add(c);
            }
            return list;
        }

        public Customer GetById(int cust_id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Customer where cust_id=@cust_id";
            cmd.Parameters.AddWithValue("@cust_id", cust_id);
            dr = cmd.ExecuteReader();
            Customer c = new Customer();
            while (dr.Read())
            {
                c.cust_id = Convert.ToInt32(dr[0]);
                c.cust_fnm = Convert.ToString(dr[1]);
                c.cust_lnm = Convert.ToString(dr[2]);
                c.cust_shipping_addr = Convert.ToString(dr[3]);
                c.cust_billing_addr = Convert.ToString(dr[4]);
                c.cust_city = Convert.ToString(dr[5]);
                c.cust_pincode = Convert.ToString(dr[6]);
                c.cust_mobile = Convert.ToString(dr[7]);
                c.cust_email = Convert.ToString(dr[8]);
                c.cust_pass = Convert.ToString(dr[9]);
            }
            return c;
        }

        public int Insert(Customer c)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "insert into Customer values(@cust_id, @cust_fnm, @cust_lnm, @cust_shipping_addr, @cust_billing_addr, @cust_city, @cust_pincode, @cust_mobile, @cust_email, @cust_pass)";
            cmd.Parameters.AddWithValue("@cust_id", c.cust_id);
            cmd.Parameters.AddWithValue("@cust_fnm", c.cust_fnm);
            cmd.Parameters.AddWithValue("@cust_lnm", c.cust_lnm);
            cmd.Parameters.AddWithValue("@cust_shipping_addr", c.cust_shipping_addr);
            cmd.Parameters.AddWithValue("@cust_billing_addr", c.cust_billing_addr);
            cmd.Parameters.AddWithValue("@cust_city", c.cust_city);
            cmd.Parameters.AddWithValue("@cust_pincode", c.cust_pincode);
            cmd.Parameters.AddWithValue("@cust_mobile", c.cust_mobile);
            cmd.Parameters.AddWithValue("@cust_email", c.cust_email);
            cmd.Parameters.AddWithValue("@cust_pass", c.cust_pass);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public int Update(Customer c)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "update Customer set cust_fnm=@cust_fnm, cust_lnm=@cust_lnm, cust_shipping_addr=@cust_shipping_addr, cust_billing_addr=@cust_billing_addr, cust_city=@cust_city, cust_pincode=@cust_pincode, cust_mobile=@cust_mobile, cust_email=@cust_email, cust_pass=@cust_pass where cust_id=@cust_id";
            cmd.Parameters.AddWithValue("@cust_id", c.cust_id);
            cmd.Parameters.AddWithValue("@cust_fnm", c.cust_fnm);
            cmd.Parameters.AddWithValue("@cust_lnm", c.cust_lnm);
            cmd.Parameters.AddWithValue("@cust_shipping_addr", c.cust_shipping_addr);
            cmd.Parameters.AddWithValue("@cust_billing_addr", c.cust_billing_addr);
            cmd.Parameters.AddWithValue("@cust_city", c.cust_city);
            cmd.Parameters.AddWithValue("@cust_pincode", c.cust_pincode);
            cmd.Parameters.AddWithValue("@cust_mobile", c.cust_mobile);
            cmd.Parameters.AddWithValue("@cust_email", c.cust_email);
            cmd.Parameters.AddWithValue("@cust_pass", c.cust_pass);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public SqlDataReader CustomerList()
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Customer";
            dr = cmd.ExecuteReader();
            return (dr);
        }


        public bool Checkcustomerlogin(string cust_email, string cust_pass)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Customer where cust_email = @cust_email AND cust_pass = @cust_pass";
            cmd.Parameters.AddWithValue("@cust_email", cust_email);
            cmd.Parameters.AddWithValue("@cust_pass", cust_pass);
            dr = cmd.ExecuteReader();
            Customer c = new Customer();
            if (dr.Read())
            {
                return true;
            }

            return false;
        }

        public int Show(string cust_email, string cust_pass)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Customer where cust_email = @cust_email AND cust_pass = @cust_pass";
            cmd.Parameters.AddWithValue("@cust_email", cust_email);
            cmd.Parameters.AddWithValue("@cust_pass", cust_pass);
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                int cid =Convert.ToInt32(dr[0]);
                return cid;
            }
            return 0;
        }
    }
}

                        

    


