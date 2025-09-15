using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Runtime.Serialization;
using System.Runtime;
using System.Xml.Schema;

namespace Bankrablas
{
    internal class Palya
    {
        public VarosElem[,] Varos = new VarosElem[25, 25];
        public List<(int x, int y)> whiskeyCords = new List<(int x, int y)>();
        public List<Bandita> Banditak=new List<Bandita>();
        public Seriff seriff;

        public Palya() {
            PalyaGen();
        }

        private void PalyaGen()
        {
            Random r=new Random();

            //ground
            for (int i = 0; i < Varos.GetLength(0); i++)
            {
                for(int j = 0; j < Varos.GetLength(1); j++)
                {
                    Varos[i, j] = new Ground();
                }
            }

            //seriff
            seriff = new Seriff(Varos, this);
            seriff.posX = r.Next(0, 25);
            seriff.posY = r.Next(0, 25);
            Varos[seriff.posX, seriff.posY]=seriff;

            int whiskeyCount = 0; //3
            int aranyrogCount = 0; //5
            int banditaCount = 0; //4

            while (whiskeyCount+banditaCount+aranyrogCount<12)
            {
                int randomX = r.Next(0, 25);
                int randomY = r.Next(0, 25);

                if (Varos[randomX, randomY].GetType() == typeof(Ground))
                {
                    if (whiskeyCount < 3)
                    {
                        Varos[randomX, randomY] = new Whiskey();
                        whiskeyCount++;
                    }
                    else if(aranyrogCount < 5)
                    {
                        Varos[randomX, randomY]=new Aranyrog();
                        aranyrogCount++;
                    }
                    else if(banditaCount < 4)
                    {
                        Bandita b=new Bandita(randomX, randomY);
                        Varos[randomX, randomY] = b;
                        banditaCount++;
                        Banditak.Add(b);
                    }
                }
            }

            //barkad     
            int barikadCount = 0;
            while (barikadCount <= 80)
            {
                int barikadX = r.Next(0, 25);
                int barikadY= r.Next(0, 25);
                if(Varos[barikadX, barikadY] is Ground)
                {
                    Varos[barikadX, barikadY] = new Barikad();
                    barikadCount++;
                }
            }
            
            //varoshaza
            Varos[r.Next(0, 25), r.Next(0, 25)]=new Varoshaza();

            
            foreach(var bandita in Banditak)
            {
                bandita.Varos = Varos;
            }
        }

        
        public void PalyaKiiras()
        {
            for (int i = 0; i < Varos.GetLength(0); i++)
            {
                for (int j = 0; j < Varos.GetLength(1); j++)
                {
                    if (Varos[i, j].felfedve)
                    {
                        if (Varos[i, j] is Ground)
                        {
                            Console.BackgroundColor = ConsoleColor.Green;
                            Console.Write(Varos[i, j].ToString());
                        }
                        else if (Varos[i, j] is Bandita)
                        {
                            Console.BackgroundColor = ConsoleColor.Red;
                            Console.Write(Varos[i, j].ToString());
                        }
                        else if (Varos[i, j] is Seriff)
                        {
                            Console.BackgroundColor = ConsoleColor.Blue;
                            Console.ForegroundColor = ConsoleColor.Black;
                            Console.Write(Varos[i, j].ToString());
                        }
                        else if (Varos[i, j] is Whiskey)
                        {
                            Console.BackgroundColor = ConsoleColor.White;
                            Console.ForegroundColor = ConsoleColor.Black;
                            Console.Write(Varos[i, j].ToString());
                        }
                        else if (Varos[i, j] is Aranyrog)
                        {
                            Console.BackgroundColor = ConsoleColor.DarkYellow;
                            Console.ForegroundColor = ConsoleColor.Black;
                            Console.Write(Varos[i, j].ToString());
                        }
                        else if (Varos[i, j] is Barikad)
                        {
                            Console.BackgroundColor = ConsoleColor.Black;
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write(Varos[i, j].ToString());
                        }
                        else if (Varos[i, j] is Varoshaza)
                        {
                            Console.BackgroundColor = ConsoleColor.Magenta;
                            Console.ForegroundColor = ConsoleColor.Black;
                            Console.Write(Varos[i, j].ToString());
                        }
                    }
                    
                    else
                    {
                        Console.BackgroundColor=ConsoleColor.Black;
                        Console.ForegroundColor=ConsoleColor.White;
                        Console.Write(" ? ");
                    }
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
        }

        public void Update()
        {
            Console.Clear();
            seriff.Lathatosag();
            PalyaKiiras();
            Console.WriteLine();
            Console.WriteLine($"Seriff hp: {seriff.hp} | Aranyrogok: {seriff.aranyrogCount}/5 | frames: {seriff.frames}" );

            System.Threading.Thread.Sleep(50);
        }


        public void ujWhiskey()
        {
            Random r = new Random();

            int ujWhiskeyCount = 0;
            while (ujWhiskeyCount !=1)
            {
                int x = r.Next(0, 25);
                int y = r.Next(0, 25);
                bool felfedeve = Varos[x, y].felfedve;
                if (Varos[x, y] is Ground)
                {
                    Varos[x, y] = new Whiskey();
                    ujWhiskeyCount++;
                    whiskeyCords.Add((x, y));
                    Varos[x, y].felfedve = felfedeve;
                }
            }
        }
    }
}
