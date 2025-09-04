using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFcore.homework
{
    
    public class customertble

    {
        [Key]
        public int customer_id { get; set; }              // Maps to [customer_id] (IDENTITY, PRIMARY KEY)
        public string customer_name { get; set; }         // Maps to [customer_name] (varchar(50), NOT NULL)
        public string product_name { get; set; }          // Maps to [product_name] (varchar(50), NOT NULL)
        public int customer_age { get; set; }             // Maps to [customer_age] (int, NOT NULL)
        public string address { get; set; }              // Maps to [address] (varchar(50), NOT NULL)
        public bool? delete_flag { get; set; }
    }
}
