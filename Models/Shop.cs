using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LazarDariaLab7.Models
{
    public class Shop
    {

        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        public string ShopName { get; set; }

        public string Adress { get; set; }

        public string ShopDetails => ShopName + "\n" + Adress;

    }
}
