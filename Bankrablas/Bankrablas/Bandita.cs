using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bankrablas
{
    internal class Bandita : VarosElem
    {
        public int hp, posX, posY, aranyrogCount;
        public VarosElem[,] Varos;
        //atk 4-15

        public Bandita()
        {
            hp = 100;
            //this.Varos = Varos;
        }

        public Bandita(int posX, int posY)
        {
            this.posX = posX;
            this.posY = posY;
            hp = 100;
        }

        public override string ToString()
        {
            return " B ";
        }


        public void banditaMove()
        {
            Random r = new Random();
            
                for (int i = posX - 1; i <= posX + 1; i++)
                {
                    for (int j = posY - 1; j <= posY + 1; j++)
                    {
                        if (i >= 0 && i < Varos.GetLength(0) && j >= 0 && j < Varos.GetLength(1))
                        {
                            if (Varos[i, j].GetType() == typeof(Aranyrog))
                            {
                                Varos[i, j] = new Ground();
                                aranyrogCount++;
                            }
                        }
                    }
                }

            List<(int x, int y)> randomDir = new List<(int x, int y)>
                {
                    (1, 0),
                    (0, 1),
                    (-1, 0),
                    (0, -1)
                };
            asd:
                (int x, int y) nextDir = randomDir[r.Next(0, randomDir.Count())];

                int nextX = posX + nextDir.x;
                int nextY = posY + nextDir.y;

            if (nextX >= 0 && nextX < Varos.GetLength(0)
                && nextY >= 0 && nextY < Varos.GetLength(1)
                && Varos[nextX, nextY].GetType() == typeof(Ground))
            {
                //ha a bandita revealed helyre megy akkor valamiert unrevealed lesz
                bool felfedeveKovi = Varos[nextX, nextY].felfedve;
                Ground g = new Ground();
                g.felfedve = false;
                if (Varos[posX, posY].felfedve)
                {
                    g.felfedve = true;
                }

                Varos[posX, posY] = g;

                posX = nextX;
                posY = nextY;

                felfedve = felfedeveKovi;
                Varos[posX, posY] = this;
            }
            else goto asd;
            }
        }
    }
