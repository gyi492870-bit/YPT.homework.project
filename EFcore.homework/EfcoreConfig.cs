using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFcore.homework
{
    public class EfcoreConfig : DbContext
    {
        

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            SqlConnectionStringBuilder Sql = new SqlConnectionStringBuilder()
            {
                DataSource = ".",
                InitialCatalog = "test1",
                UserID = "sa",
                Password = "sasa@123",
                TrustServerCertificate = true

            };
            optionsBuilder.UseSqlServer(Sql.ConnectionString);
        }
        public DbSet<customertble> customertble { get; set; }

    }
}
