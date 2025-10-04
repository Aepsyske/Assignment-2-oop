using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Assignment 2
            #region Q1
            //Person[] p = new Person[3];
            //p[0].Name = "Abdelaziz";
            //p[0].Age = 20;

            //p[1].Name = "Tarek";
            //p[1].Age = 21;

            //p[2].Name = "Ahmad";
            //p[2].Age = 22;
            //int i = 0;
            //foreach (Person person in p)
            //{
            //    i++;
            //    Console.WriteLine($"Person {i} Details");
            //    Console.WriteLine($"Name : {person.Name}\nAge : {person.Age}");
            //    Console.WriteLine();
            //}
            #endregion

            #region Q2
            //Point p1 = new Point();
            //Point p2 = new Point();

            //Console.WriteLine("First Point Coordinates");
            //Console.Write("X : ");
            //p1.X = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Y : ");
            //p1.Y = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("Second Point Coordinates");
            //Console.Write("X : ");
            //p2.X = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Y : ");
            //p2.Y = Convert.ToDouble(Console.ReadLine());

            //double d = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) - Math.Pow(p2.Y - p1.Y, 2));
            //Console.WriteLine($"Distance Between Two Points : {d}");
            #endregion

            #region Q3
            //Person[] p = new Person[3];
            //for (int i = 0; i < p.Length; i++)
            //{
            //    Console.WriteLine($"Enter Person {i+1}'s Details");
            //    Console.Write("Name : ");
            //    p[i].Name = Console.ReadLine();
            //    Console.Write("Age : ");
            //    p[i].Age = Convert.ToInt32(Console.ReadLine());
            //}
            //int oldest = p[0].Age;
            //for (int i = 0; i < p.Length; i++)
            //{
            //    if (p[i].Age > oldest)
            //    {
            //        oldest = p[i].Age;
            //    }
            //}
            //Console.Clear();
            //for (int i = 0; i < p.Length; i++)
            //{
            //    if (oldest == p[i].Age)
            //    {
            //        Console.WriteLine($"Oldest Person Is");
            //        Console.WriteLine($"Name : {p[i].Name}\nAge : {p[i].Age}");
            //    }
            #endregion

            #region Q4
            //Console.Write("Enter Width : ");
            //double w = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter Height : ");
            //double h = Convert.ToDouble(Console.ReadLine());

            //Rectangle r = new Rectangle();
            //r.Width = w; r.Height = h;
            //r.DisplayInfo();
            #endregion
        }
    }
}
