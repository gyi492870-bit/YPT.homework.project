using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EFcore.homework
{
    public class Efcoreservice
    {
       

        public void Read()
        {
            EfcoreConfig config = new EfcoreConfig();
            List<customertble> cus = config.customertble.ToList();

            foreach (customertble c in cus)
            {
                Console.WriteLine($"{c.customer_id} - {c.customer_name} - {c.product_name} - {c.customer_age}");
            }
        }
        public void create() 
        {
            EfcoreConfig config = new EfcoreConfig();
            customertble cust = new customertble()
            {
                customer_name = "KO lin",
                customer_age = 30,
                product_name = "Tyota car",
                address = "sule",
                delete_flag = false
            };
            config.customertble.Add(cust);
          int result = config.SaveChanges();
            Console.WriteLine(result>0 ? "successful" : "failed");


        }
        public void update()
        
        { 
          EfcoreConfig config = new EfcoreConfig();
            customertble? edit = config.customertble.Where(x=>x.customer_id == 10).FirstOrDefault();

            if(edit != null)
            {
                edit.customer_age = 30;
              int result = config.SaveChanges();
                Console.WriteLine(result>0 ? "successful":"failed");

            }
        
        }
        public void delete() { 
        
           EfcoreConfig config= new EfcoreConfig();
            customertble ? edit =config.customertble.Where(x=>x.customer_id==6).FirstOrDefault();

            if (edit != null)
            {
                edit.delete_flag = true;
             int result = config.SaveChanges();

                Console.WriteLine(result>0 ? "successful" :"failed");
            }

        
        }
    }
}
