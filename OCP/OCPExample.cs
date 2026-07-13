using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SOLID.OCP
{
    public class OCPExample
    {

        public void Run()
        {
            var shapes = new List<Shape>();

            shapes.Add(new RectangleShape { Height = 2.0D, Width = 2.0D });
            shapes.Add(new RectangleShape { Height = 3.0D, Width = 3.0D });

            // OCP: new shapes are added by creating new classes, not by changing the area loop.
            shapes.Add(new CircleShape { Radius = 10D });
            shapes.Add(new CircleShape { Radius = 20D });
            shapes.Add(new TriangleShape { Base = 6D, Height = 4D });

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



        /// <summary>
        /// Sometimes you want to provide a default implementation for some methods, while leaving others abstract.
        /// </summary>
        public virtual void Describe()
        {
            Console.WriteLine("This is a shape.");
        }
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

    public class TriangleShape : Shape
    {
        public double Base { get; set; }
        public double Height { get; set; }

        public override double CalculateArea()
        {
            return (Base * Height) / 2.0D;
        }
    }


}
