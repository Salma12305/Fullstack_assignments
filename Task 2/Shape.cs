using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment1_task2_
{
    public abstract class Shape
    {
        public abstract double Area();
        
        public void Describe()
        {
            Console.WriteLine($"Shape is {GetType().Name} & Area: {Area()}");
        }
    }
}
