using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YPT.homework.project
{
    public class ADodotnetservice
    {
        SqlConnectionStringBuilder sql = new SqlConnectionStringBuilder()
        {
            DataSource =".",
            InitialCatalog= "test1",
            UserID="sa",
            Password="sasa@123",
            TrustServerCertificate=true


        };
        




    public void Read()
        {
            SqlConnection sb = new SqlConnection(sql.ConnectionString); 
            sb.Open();

            string query = @"SELECT [customer_id]
      ,[customer_name]
      ,[product_name]
      ,[customer_age]
      ,[address]
      ,[delete_flag]
  FROM [dbo].[customertble]";

      SqlCommand cmd = new SqlCommand(query, sb);
      SqlDataAdapter adapter = new SqlDataAdapter(cmd);
     DataTable dataTable = new DataTable();
     adapter.Fill(dataTable);
            foreach (DataRow row in dataTable.Rows)
            {
                Console.WriteLine($"{row["customer_name"]} - {row["product_name"]} - {row["customer_age"]}");
            }




        }
        public void create() {
            SqlConnection sb = new SqlConnection(sql.ConnectionString);
            sb.Open();
            String query = @"INSERT INTO [dbo].[customertble]
           ([customer_name]
           ,[product_name]
           ,[customer_age]
           ,[address]
           ,[delete_flag])
     VALUES
           ('Ye Paing Tun','table','23','North Dagon',0);
          


";           SqlCommand cmd = new SqlCommand(query, sb);
            cmd.ExecuteNonQuery();
            int result = cmd.ExecuteNonQuery() ;

            Console.WriteLine(result > 0  ? "successful" : "failed");

        }

        public void update() {
            SqlConnection sb = new SqlConnection(sql.ConnectionString);
            sb.Open();
            String query = @"update customertble
set customer_name ='kyaw zin thant'
where customer_id =2";

            SqlCommand cmd = new SqlCommand(query, sb);
            cmd.ExecuteNonQuery();
            int result = cmd.ExecuteNonQuery() ;
            Console.WriteLine(result > 0 ? "sucessful" : "failed");

        }
        public void delete() {
            SqlConnection sb = new SqlConnection(sql.ConnectionString);
            sb.Open ();

            String query = @"update customertble
set product_name ='BMW'
where delete_flag =1";

            SqlCommand cmd = new SqlCommand(query, sb);
            cmd.ExecuteNonQuery();
            int result = cmd.ExecuteNonQuery() ;
            Console.WriteLine(result>0 ? "sucessful":"failed");


        }
    }
}

