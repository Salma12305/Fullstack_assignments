using assignment1_task2_.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment1_task2_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Shape[] shapes = new Shape[]
            {
                new Circle(5),
                new Rectangle(4, 6),
                new Triangle(6, 8)
            };

            foreach (Shape shape in shapes)
            {
                shape.Describe();

                if (shape is IDrawable drawable)
                {
                    drawable.Draw();
                }
            }

            List<IResizable> Resizable = new List<IResizable>();
            foreach (Shape shape in shapes)
            {
                if (shape is IResizable resizable)
                {
                    Resizable.Add(resizable);
                }
            }

            ScaleAll(Resizable, 2);

            Console.WriteLine("After scaling:");

            foreach (Shape shape in shapes)
            {
                shape.Describe();
            }
        }

        public static void ScaleAll(IEnumerable<IResizable> items, double factor)
        {
            foreach (var item in items)
            {
                item.Scale(factor);
            }
        }
    }
}