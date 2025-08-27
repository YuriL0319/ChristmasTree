using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ChristmasTree;

namespace Kata
{
    public class Kata
    {

        public static string christmasTree(int height)
        {
            string result = "";
            List<string> list = new List<string>();
            List<string> tree = new List<string>();
            if (height >= 3)
            {
                int count = height / 3;
                count *= 3;
                int len = (count / 3 + 2) * 2 - 1; 
                Console.WriteLine($"count = {count} len = {len}");

                for (int i = 0; i < count / 3 + 2; i++)
                {
                    string str1 = new string(' ', (len  - 2 * i - 1) / 2);
                    string str = str1 + new string('*',  2 * i + 1) + "\r\n";
                    list.Add(str);
                    //Console.WriteLine($"({str.Length}) {str} ");
                }
                for (int i = 0; i < count / 3; i++)
                {
                    tree.AddRange(list.Skip(i).Take(3).ToList());
                }
                string strEnd1 = new string(' ', (len - 3) / 2);
                string strENd = strEnd1 +  new string('#', 3);
                //Console.WriteLine($"({strENd.Length}) {strENd} ");
                tree.Add(strENd);
            }
                       
            foreach (string p in tree)
            {
                result += p;
                Console.Write($"{p}");
            }
            
            return result;
        }

    }

    public partial class Program
    {

        static void Main(string[] args)
        {
            //Kata.christmasTree(1);
            Kata.christmasTree(3);
            //Kata.christmasTree(5);
            //Kata.christmasTree(8);
            //Kata.christmasTree(9);
            Kata.christmasTree(10);



        }
    }
}
