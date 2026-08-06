using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using assignment1_task2_.Interface;

namespace assignment1_task2_
{
    public class Triangle : Shape,IDrawable, IResizable
    {
         public double Base { get; set; }
        public double Height { get; set; }

        public Triangle(double baseL, double height)
        {
            Base = baseL;
            Height = height;
        }

        public override double Area()
        {
            return 0.5 * Base * Height;
        }

        public void Draw()
        {
            Console.WriteLine("    *    ");
            Console.WriteLine("   * *   ");
            Console.WriteLine("  *****  ");
        }

        public void Scale(double factor)
        {
            Base *= factor;
            Height *= factor;
        }
    }
}

