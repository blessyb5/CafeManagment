
using System.Data;
using Microsoft.Data.SqlClient;
using CafeManagment.Models;
    namespace CafeManagment.DAL
{
    public class CafeDAL
    {
        private readonly string _connectionString;
        public CafeDAL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }
        public List<Category> GetCategories()
        {
            List<Category> categoryList = new List<Category>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT *FROM Categories", con);
                con.Open();
                SqlDataReader dr=cmd.ExecuteReader();
                while (dr.Read())
                {
                    categoryList.Add(new Category
                    {
                        cid = Convert.ToInt32(dr["Cid"]),
                        C_Name = dr["C_Name"].ToString() ?? "",
                        Image = dr["Image"].ToString() ?? ""
                    });
                }
            }
            return categoryList;
        }
        public bool AddItem(Item item)
        {
            using (SqlConnection con=new SqlConnection(_connectionString))
            {
                string query = "INSERT INTO Items(Cid,Name,Description,Price,Image,IsAvailable)" +
                    "VALUES(@cid,@name,@desc,@price,@img,1)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@cid", item.cid);
                cmd.Parameters.AddWithValue("@name", item.Name);
                cmd.Parameters.AddWithValue("@desc", item.Description ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@price", item.Price);
                cmd.Parameters.AddWithValue("@img", item.Image ?? (object)DBNull.Value);
                con.Open();
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }
        public bool InsertCategory(Category cat)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "INSERT INTO Categories(C_Name,Image) VALUES(@name,@img)";
                SqlCommand cmd=new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", cat.C_Name);
                cmd.Parameters.AddWithValue("@img", cat.Image ?? (object)DBNull.Value);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public List<Item> GetItemsByCategory(int cid)
        { 
            List<Item> itemList=new List<Item>();
            using (SqlConnection con= new SqlConnection(_connectionString))
            {
                string query = "SELECT *FROM ItemS WHERE Cid=@cid AND IsAvailable=1";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@cid", cid);
                con.Open();
                using(SqlDataReader dr=cmd.ExecuteReader())
                {
                    while(dr.Read())
                    {
                        itemList.Add(new Item
                        {
                            ItemId = Convert.ToInt32(dr["ItemId"]),
                            cid = Convert.ToInt32(dr["Cid"]),
                            Name = dr["Name"]?.ToString() ?? "",
                            Description = dr["Description"]?.ToString() ?? "",
                            Price = Convert.ToDecimal(dr["Price"]),
                            Image = dr["Image"]?.ToString() ?? ""
                        });
                    }
                }
            }
            return itemList;
        }

        public List<Item> GetAllItems()
        {
            List<Item> itemsList = new List<Item>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT ItemId, Name, Description, Price, Image, cid FROM Items ORDER BY ItemId DESC";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        itemsList.Add(new Item
                        {
                            ItemId = Convert.ToInt32(dr["ItemId"]),
                            Name = dr["Name"]?.ToString() ?? "",
                            Description = dr["Description"]?.ToString() ?? "",
                            Price = Convert.ToDecimal(dr["Price"]),
                            Image = dr["Image"]?.ToString() ?? "",
                            cid = Convert.ToInt32(dr["cid"])
                        });
                    }
                }
            }
            return itemsList;
        }
        public bool DeleteItem(int itemId)
        {
            int rowsAffected = 0;
            using (SqlConnection con=new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Items WHERE ItemId=@ItemId";
                SqlCommand cmd=new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ItemId", itemId);
                con.Open();
                rowsAffected=cmd.ExecuteNonQuery();
            }
            return rowsAffected > 0;
        }
        public Item? GetItemById(int itemId)
        {
            Item? item = null;
            using (SqlConnection con=new SqlConnection(_connectionString))
            {
                string query = "SELECT ItemId, Name, Description, Price, Image, cid FROM Items WHERE ItemId = @ItemId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ItemId", itemId);
                con.Open();
                using (SqlDataReader dr=cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        item = new Item
                        {
                            ItemId = Convert.ToInt32(dr["ItemId"]),
                            Name = dr["Name"]?.ToString() ?? "",
                            Description = dr["Description"]?.ToString() ?? "",
                            Price = Convert.ToDecimal(dr["Price"]),
                            Image = dr["Image"]?.ToString() ?? "",
                            cid = Convert.ToInt32(dr["cid"])
                        };
                    }
                }
            }
            return item;
        }
        public bool UpdateItem(Item item)
        {
            int rowsAffected = 0;
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Items SET Name = @Name, Description = @Description, Price = @Price, Image = @Image, cid = @cid WHERE ItemId = @ItemId";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Name", item.Name);
                cmd.Parameters.AddWithValue("@Description", item.Description);
                cmd.Parameters.AddWithValue("@Price", item.Price);
                cmd.Parameters.AddWithValue("@Image", item.Image);
                cmd.Parameters.AddWithValue("@cid", item.cid);
                cmd.Parameters.AddWithValue("@ItemId", item.ItemId);

                con.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            return rowsAffected > 0;
        }
    }
}
