using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Product
    {
        public int ProductsID { get; set; }

        public int CategoryID { get; set; }
        public string imgUrl { get; set; }
        public string ProductName { get; set; }
        public string ProductDescreption { get; set; }
        public float price { get; set; }
    }
}
