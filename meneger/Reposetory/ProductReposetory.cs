using Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reposetory
{
    public class ProductReposetory
    {
        string Data_Source = "Data Source=DESKTOP-R5RADSP;Initial Catalog=MyShop330683525;Integrated Security=True;Trust Server Certificate=True";
        public string SetProduct(int categoryID,string name,string descreption,float price,
        string imgUrl)
        {
            string queryString = " INSERT INTO Products (CategoryID,ProductsName,ProductsDescreption,price,imgUrl)" +
                "VALUES (@categoryID,@name,@descreption,@price,@imgUrl)";
            using (SqlConnection connection = new SqlConnection(Data_Source))
            {
                SqlCommand command = new SqlCommand(queryString, connection);
                command.Parameters.Add("@categoryID", SqlDbType.SmallInt).Value = categoryID;
                command.Parameters.Add("@name", SqlDbType.VarChar, 100).Value = name;
                command.Parameters.Add("@descreption", SqlDbType.VarChar, 200).Value = descreption;
                command.Parameters.Add("@price", SqlDbType.Float).Value = price;

                command.Parameters.Add("@imgUrl", SqlDbType.VarChar, 200).Value = imgUrl;
                command.Connection.Open();
                try
                {
                    int secseed = (Int32)command.ExecuteNonQuery();
                    if (secseed == 0)
                    {
                        return "adding failed";
                    }
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
                return "adding secseed";
            }
        }


        public List<Product>? GetProducts()
        {
            using (SqlConnection connection = new SqlConnection(Data_Source))
            {
                string queryString = " SELECT * FROM Products";
                SqlCommand command = new SqlCommand(queryString, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    List<Product> resulte = new List<Product>();
                    while (reader.Read())
                    {
                        Product tempForList = new Product();
                        tempForList.ProductsID = reader.GetInt16(0);
                        tempForList.CategoryID = reader.GetInt16(1);
                        tempForList.ProductName = reader.GetString(2);
                        tempForList.ProductDescreption = reader.GetString(3);
                        tempForList.price = (float)reader.GetDouble(4);
                        tempForList.imgUrl = reader.GetString(5);
                        resulte.Add(tempForList);
                    }
                    reader.Close();
                    return resulte;
                }
                else
                {
                    reader.Close();
                    return null;
                }
            }
        }
    }
}
