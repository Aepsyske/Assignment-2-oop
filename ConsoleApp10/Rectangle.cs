using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    public struct Rectangle
    {
        private double width, height;

        public double Width
        {
            get { return width; }
            set { width = value < 0 ?  throw new ArgumentException("Width Must Be Positive") : value; }
        }

        public double Height
        {
            get { return height; }
            set { height = value < 0 ? throw new ArgumentException("Height Must Be Positive") : value; }
        }

        public double Area()
        {
            return width * height;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"\nRectangle's Dimensions : [{width}, {height}]" );
            Console.WriteLine($"Area = {Area()}");
        }
    }
}
