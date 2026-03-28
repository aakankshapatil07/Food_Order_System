using Microsoft.Data.SqlClient;

namespace FoodOrderSystemProject.Models
{
    public class Order_detailRepository : IOrder_detailRepository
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

        public int Delete(int Order_det_id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "delete from Order_detail where Order_det_id=@Order_det_id";
            cmd.Parameters.AddWithValue("@Order_det_id", Order_det_id);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public List<Order_detail> GetAll()
        {
            openConnection();
            List<Order_detail> list = new List<Order_detail>();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Order_detail";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Order_detail od = new Order_detail();
                od.Order_det_id = Convert.ToInt32(dr[0]);
                od.Order_id = Convert.ToInt32(dr[1]);
                od.food_id = Convert.ToInt32(dr[2]);
                od.rate = Convert.ToInt32(dr[3]);
                od.qty = Convert.ToInt32(dr[4]);
                od.amt = Convert.ToInt32(dr[5]);

                list.Add(od);
            }
            return list;
        }
        
        public Order_detail GetById(int Order_det_id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Order_detail where Order_det_id=@Order_det_id";
            cmd.Parameters.AddWithValue("@Order_det_id", Order_det_id);
            dr = cmd.ExecuteReader();
            Order_detail od = new Order_detail();
            while (dr.Read())
            {
                od.Order_det_id = Convert.ToInt32(dr[0]);
                od.Order_id = Convert.ToInt32(dr[1]);
                od.food_id = Convert.ToInt32(dr[2]);
                od.rate = Convert.ToInt32(dr[3]);
                od.qty = Convert.ToInt32(dr[4]);
                od.amt = Convert.ToInt32(dr[5]);
            }
            return od;
        }

        public int Insert(Order_detail od)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "insert into Order_detail values(@Order_det_id, @Order_id, @food_id, @rate, @qty, @amt)";
            cmd.Parameters.AddWithValue("@Order_det_id", od.Order_det_id);
            cmd.Parameters.AddWithValue("@Order_id", od.Order_id);
            cmd.Parameters.AddWithValue("@food_id", od.food_id);
            cmd.Parameters.AddWithValue("@rate", od.rate);
            cmd.Parameters.AddWithValue("@qty", od.qty);
            cmd.Parameters.AddWithValue("@amt", od.amt);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public int Update(Order_detail od)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "update Order_detail set Order_id=@Order_id, food_id=@food_id, rate=@rate, qty=@qty, amt=@amt where Order_det_id=@Order_det_id";
            cmd.Parameters.AddWithValue("@Order_det_id", od.Order_det_id);
            cmd.Parameters.AddWithValue("@Order_id", od.Order_id);
            cmd.Parameters.AddWithValue("@food_id", od.food_id);
            cmd.Parameters.AddWithValue("@rate", od.rate);
            cmd.Parameters.AddWithValue("@qty", od.qty);
            cmd.Parameters.AddWithValue("@amt", od.amt);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public SqlDataReader Order_detailList()
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Order_detail";
            dr = cmd.ExecuteReader();
            return (dr);
        }


        public List<dynamic> ordermasterwiseorderdetail(int id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select Order_det_id, Order_Master.cust_id, Food_master.cat_id, Order_detail.rate, Order_detail.qty, amt from Order_detail, Order_Master, Food_master where Order_Master.Order_id=Order_detail.Order_id and Order_detail.food_id=Food_master.food_id and Order_detail.Order_id=" + id;
            dr = cmd.ExecuteReader();
            var list1 = new List<dynamic>();
            while (dr.Read())
            {

                var ele = new
                {
                    Order_det_id = Convert.ToInt32(dr[0]),

                    cust_id = Convert.ToInt32(dr[1]),

                    cat_id = Convert.ToInt32(dr[2]),

                    rate = Convert.ToInt32(dr[3]),

                    qty = Convert.ToInt32(dr[4]),

                    amt = Convert.ToInt32(dr[5]),

                };
                list1.Add(ele);
            }
            return list1;
        }

        public List<dynamic> foodmasterwiseorderdetail(int id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select Order_det_id, Order_Master.cust_id, Food_master.cat_id, Order_detail.rate, Order_detail.qty, amt from Order_detail, Order_Master, Food_master where Order_Master.Order_id=Order_detail.Order_id and Order_detail.food_id=Food_master.food_id and Order_detail.food_id=" + id;
            dr = cmd.ExecuteReader();
            var list2 = new List<dynamic>();
            while (dr.Read())
            {

                var ele = new
                {
                    Order_det_id = Convert.ToInt32(dr[0]),

                    cust_id = Convert.ToInt32(dr[1]),

                    cat_id = Convert.ToInt32(dr[2]),

                    rate = Convert.ToInt32(dr[3]),

                    qty = Convert.ToInt32(dr[4]),

                    amt = Convert.ToInt32(dr[5])

                };
                list2.Add(ele);
            }
            return list2;
        }
    }
}
