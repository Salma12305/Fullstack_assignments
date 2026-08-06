using assignment1_task2_.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment1_task2_
{
    public class Circle : Shape, IDrawable, IResizable

    {
        public double Radius { get; set; }

        public Circle(double radius) {
            Radius = radius;
        }
        public void Draw()
        {
            Console.WriteLine("   ***   ");
            Console.WriteLine("  *   *  ");
            Console.WriteLine("   ***   ");
        }
        
        public override double Area()
        {
            return Math.PI * Radius * Radius;
        }

        public void Scale(double factor)
        {
            Radius *= factor;
        }

    }
}
