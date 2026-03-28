using Microsoft.Data.SqlClient;

namespace FoodOrderSystemProject.Models
{
    public class receiptRepository : IreceiptRepository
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

        public int Delete(int rec_id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "delete from receipt where rec_id=@rec_id";
            cmd.Parameters.AddWithValue("@rec_id", rec_id);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public List<receipt> GetAll()
        {
            openConnection();
            List<receipt> list = new List<receipt>();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from receipt";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                receipt r = new receipt();
                r.rec_id = Convert.ToInt32(dr[0]);
                r.Order_id = Convert.ToInt32(dr[1]);
                r.rec_date = Convert.ToDateTime(dr[2]);
                r.cart_amt = Convert.ToInt32(dr[3]);
                list.Add(r);
            }
            return list;
        }

        public receipt GetById(int rec_id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from receipt where rec_id=@rec_id";
            cmd.Parameters.AddWithValue("@rec_id", rec_id);
            dr = cmd.ExecuteReader();
            receipt r = new receipt();
            while (dr.Read())
            {
                r.rec_id = Convert.ToInt32(dr[0]);
                r.Order_id = Convert.ToInt32(dr[1]);
                r.rec_date = Convert.ToDateTime(dr[2]);
                r.cart_amt = Convert.ToInt32(dr[3]);
            }
            return r;
        }

        public int Insert(receipt r)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "insert into receipt values(@rec_id, @Order_id, @rec_date, @cart_amt)";
            cmd.Parameters.AddWithValue("@rec_id", r.rec_id);
            cmd.Parameters.AddWithValue("@Order_id", r.Order_id);
            cmd.Parameters.AddWithValue("@rec_date", r.rec_date);
            cmd.Parameters.AddWithValue("@cart_amt", r.cart_amt);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public int Update(receipt r)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "update receipt set Order_id=@Order_id, rec_date=@rec_date, cart_amt=@cart_amt where rec_id=@rec_id";
            cmd.Parameters.AddWithValue("@rec_id", r.rec_id);
            cmd.Parameters.AddWithValue("@Order_id", r.Order_id);
            cmd.Parameters.AddWithValue("@rec_date", r.rec_date);
            cmd.Parameters.AddWithValue("@cart_amt", r.cart_amt);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public SqlDataReader receiptList()
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from receipt";
            dr = cmd.ExecuteReader();
            return (dr);
        }


        public List<dynamic> Datewisereceipt(string fdate, string tdate)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select rec_id, Order_Master.cust_id, rec_date, cart_amt from Order_Master, receipt where Order_Master.Order_id=receipt.Order_id and rec_date between '" + fdate + "' and '" + tdate + "'";
            dr = cmd.ExecuteReader();
            var list = new List<dynamic>();
            while (dr.Read())
            {
                var ele = new
                {
                    rec_id = Convert.ToInt32(dr[0]),
                    cust_id = Convert.ToInt32(dr[1]),
                    rec_date = Convert.ToDateTime(dr[2]),
                    cart_amt= Convert.ToInt32(dr[3])
                };
                list.Add(ele);
            }
            return list;
        }


        public List<dynamic> ordermasterwisereceipt(int id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select rec_id, Order_Master.cust_id, rec_date, cart_amt from receipt, Order_Master where Order_Master.Order_id=receipt.Order_id and receipt.Order_id=" + id;
            dr = cmd.ExecuteReader();
            var list = new List<dynamic>();
            while (dr.Read())
            {
                var ele = new
                {
                    rec_id = Convert.ToInt32(dr[0]),
                    cust_id = Convert.ToInt32(dr[1]),
                    rec_date = Convert.ToDateTime(dr[2]),
                    cart_amt = Convert.ToInt32(dr[3]),

                };
                list.Add(ele);
            }
            return list;
        }

        public SqlDataReader Invoice(int id, int orderid)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select Order_Master.order_id,Customer.cust_fnm,date,total,gst,grandtot,Order_det_id,Order_detail.Order_id,Food_master.food_nm,Order_detail.rate,Order_detail.qty,amt,Food_master.food_id,cat_id,food_nm,food_type,Food_master.rate,Food_master.qty,ingredients,photo,Customer.cust_id,cust_fnm,cust_lnm,cust_shipping_addr,cust_billing_addr,cust_city,cust_pincode,cust_mobile,cust_email,cust_pass from Food_master,Order_Master,Order_detail,Customer where Order_Master.Order_id=Order_detail.Order_id and Food_master.food_id=Order_detail.food_id and Order_Master.cust_id=Customer.cust_id AND Order_master.order_id=" + orderid + " and Customer.cust_id=" + id;
            dr = cmd.ExecuteReader();
            return (dr);
        }
    }
}
