using Assignment5.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment5
{
    internal class Rectangle : IRectangle
    {
        public int Area { get; set; }

        public void DisplayShapInfo()
        {
            Console.WriteLine("Rectangle Shape");
        }
    }
}
