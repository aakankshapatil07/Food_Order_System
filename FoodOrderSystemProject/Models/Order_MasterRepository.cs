using Microsoft.Data.SqlClient;
using System.Data;

namespace FoodOrderSystemProject.Models
{
    public class Order_MasterRepository : IOrder_MasterRepository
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

        public int Delete(int Order_id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "delete from Order_Master where Order_id=@Order_id";
            cmd.Parameters.AddWithValue("@Order_id", Order_id);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public List<Order_Master> GetAll()
        {
            openConnection();
            List<Order_Master> list = new List<Order_Master>();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Order_Master";
            dr = cmd.ExecuteReader();

            try
            {
                while (dr.Read())
                {
                    Order_Master om = new Order_Master();

                    om.Order_id = dr[0] != DBNull.Value ? Convert.ToInt32(dr[0]) : 0;
                    om.cust_id = dr[1] != DBNull.Value ? Convert.ToInt32(dr[1]) : 0;
                    om.date = dr[2] != DBNull.Value ? Convert.ToDateTime(dr[2]) : DateTime.MinValue;
                    om.total = dr[3] != DBNull.Value ? Convert.ToInt32(dr[3]) : 0;
                    om.gst = dr[4] != DBNull.Value ? Convert.ToInt32(dr[4]) : 0; // Safely handle gst
                    om.grandtot = dr[5] != DBNull.Value ? Convert.ToInt32(dr[5]) : 0;

                    list.Add(om);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                throw;
            }
            finally
            {
                if (dr != null && !dr.IsClosed)
                    dr.Close();
                if (cn.State == ConnectionState.Open)
                    cn.Close();
            }

            return list;

        }

        public Order_Master GetById(int Order_id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Order_Master where Order_id=@Order_id";
            cmd.Parameters.AddWithValue("@Order_id", Order_id);
            dr = cmd.ExecuteReader();
            Order_Master om = new Order_Master();
            while (dr.Read())
            {
                om.Order_id = Convert.ToInt32(dr[0]);
                om.cust_id = Convert.ToInt32(dr[1]);
                om.date = Convert.ToDateTime(dr[2]);
                om.total = Convert.ToInt32(dr[3]);
                om.gst = Convert.ToInt32(dr[4]);
                om.grandtot = Convert.ToInt32(dr[5]);
            }
            return om;
        }

        public int Insert(Order_Master om)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "insert into Order_Master values(@Order_id, @cust_id, @date, @total, @gst, @grandtot)";
            cmd.Parameters.AddWithValue("@Order_id", om.Order_id);
            cmd.Parameters.AddWithValue("@cust_id", om.cust_id);
            cmd.Parameters.AddWithValue("@date", om.date);
            cmd.Parameters.AddWithValue("@total", om.total);
            cmd.Parameters.AddWithValue("@gst", om.gst);
            cmd.Parameters.AddWithValue("@grandtot", om.grandtot);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public int Update(Order_Master om)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "update Order_Master set cust_id=@cust_id, date=@date, total=@total, gst=@gst,  grandtot=@grandtot where Order_id=@Order_id";
            cmd.Parameters.AddWithValue("@Order_id", om.Order_id);
            cmd.Parameters.AddWithValue("@cust_id", om.cust_id);
            cmd.Parameters.AddWithValue("@date", om.date);
            cmd.Parameters.AddWithValue("@total", om.total);
            cmd.Parameters.AddWithValue("@gst", om.gst);
            cmd.Parameters.AddWithValue("@grandtot", om.grandtot);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public SqlDataReader Order_MasterList()
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Order_Master";
            dr = cmd.ExecuteReader();
            return (dr);
        }

        public List<dynamic> DatewiseOrder_Master(string fdate, string tdate)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select Order_id, Customer.cust_fnm, date, total, gst, grandtot from Order_Master, Customer where Customer.cust_id=Order_Master.cust_id and date between '" + fdate + "' and '" + tdate + "'";
            dr = cmd.ExecuteReader();
            var list = new List<dynamic>();
            while (dr.Read())
            {
                var ele = new
                {
                    Order_id = Convert.ToInt32(dr[0]),
                    cust_fnm = Convert.ToString(dr[1]),
                    date = Convert.ToDateTime(dr[2]),
                    total = Convert.ToInt32(dr[3]),
                    gst = Convert.ToInt32(dr[4]),
                    grandtot = Convert.ToInt32(dr[5])
                };
                list.Add(ele);
            }
            return list;
        }


        public List<dynamic> customerwiseordermaster(int id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select order_id, Customer.cust_fnm, date, total, gst, grandtot from Order_Master, Customer where Customer.cust_id=Order_Master.cust_id and Order_Master.cust_id=" + id;
            dr = cmd.ExecuteReader();
            var list = new List<dynamic>();
            while (dr.Read())
            {
                var ele = new
                {

                    order_id = Convert.ToInt32(dr[0]),
                    cust_fnm = Convert.ToString(dr[1]),
                    date = Convert.ToDateTime(dr[2]),
                    total = Convert.ToInt32(dr[3]),
                    gst = Convert.ToInt32(dr[4]),
                    grandtot = Convert.ToInt32(dr[5])


                };
                list.Add(ele);
            }
            return list;
        }

    }
}
    

