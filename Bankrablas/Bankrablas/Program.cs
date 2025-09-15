using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Bankrablas
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            Palya palya = new Palya();
            palya.Update();
            palya.seriff.alapMozgas();
            Console.ReadLine();

        }
    }
}
