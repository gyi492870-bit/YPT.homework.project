using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace Dapper.homework
{
    public class Dapperservice
    {
        SqlConnectionStringBuilder Sql = new SqlConnectionStringBuilder()
        {
            DataSource = ".",
            InitialCatalog = "test1",
            UserID = "sa",
            Password = "sasa@123",
            TrustServerCertificate=true

        };

        public void Read()
        {
          using  IDbConnection db = new SqlConnection(Sql.ConnectionString);
            db.Open();
            List<Customerlist> lst = db.Query<Customerlist>("select * from customertble").ToList();

            foreach (Customerlist item in lst)
            { Console.WriteLine($"{item.customer_id} - {item.customer_name} - {item.product_name}-{item.delete_flag}"); }
        }
        public void create()
        {
            IDbConnection db = new SqlConnection(Sql.ConnectionString);
            db.Open();
          int result=   db.Execute(@"INSERT INTO [dbo].[customertble]
           ([customer_name]
           ,[product_name]
           ,[customer_age]
           ,[address]
           ,[delete_flag])
     VALUES
           ('bo min ko','sunflower','21','south okalar','1');");


            Console.WriteLine(result > 0 ? "successful" : "failed");

        }
        public void update()
        {
            IDbConnection db= new SqlConnection(Sql.ConnectionString);
            db.Open();
          int reult=  db.Execute(@"update customertble
set product_name ='laptop'
where customer_id= 3");

            Console.WriteLine(reult>0 ? "suceessful": "failed");
        }
        public void delete()
        {
            IDbConnection db=new SqlConnection(Sql.ConnectionString);
            db.Open();
           int result = db.Execute(@"update customertble
set delete_flag = 1
where customer_id = 3");
            Console.WriteLine(result>0 ? "successful": "failed");

        }

    }
    
}
