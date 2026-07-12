using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/** 
 * Example using Single Responsibility Principle
 **/

namespace SRP
{
    public class ShapeExample
    {

        internal void Run()
        {
            var shapes = new List<Shape>();

            shapes.Add(new RectangleShape { Height = 2.0D, Width = 2.0D });
            shapes.Add(new RectangleShape { Height = 3.0D, Width = 3.0D });

            // Adding Radius shape to collection
            shapes.Add(new CircleShape { Radius = 10D });
            shapes.Add(new CircleShape { Radius = 20D });

            foreach (var shape in shapes)
            {
                double area = shape.CalculateArea();
                Console.WriteLine(area);
            }

        }
    }

    public abstract class Shape
    {
        public abstract double CalculateArea();
    }

    public class RectangleShape : Shape
    {
        public double Height { get; set; }
        public double Width { get; set; }

        public override double CalculateArea()
        {
            return Width * Height;
        }
    }

    public class CircleShape : Shape
    {
        public double Radius { get; set; }

        public override double CalculateArea()
        {
            return Math.Pow(Radius, 2) * Math.PI;
        }
    }


}
