using Assignment5.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment5
{
    internal class Circle : ICircle
    {
        public int Area { get; set; }

        public void DisplayShapInfo()
        {
            Console.WriteLine("Circle Shape");
        }
    }
}
