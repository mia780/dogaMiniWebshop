using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml.Linq;

namespace MiniWebshopDoga
{
     public class Product
    {
       
	    public int id {  get; set; }
        public required string name { get; set; }
        public decimal price {  get; set; }
        public required string category {  get; set; }
        public bool inStock { get; set; }


    }
}
