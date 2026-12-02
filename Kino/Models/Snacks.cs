using System;
using System.Collections.Generic;
using System.Text;

namespace Kino.Models
{
    public class Snacks
    {
        public string Name { get; private set; }

        public decimal Price { get; private set; }

        public Snacks(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

            
    }
}
