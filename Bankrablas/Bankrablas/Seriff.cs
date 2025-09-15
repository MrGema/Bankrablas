using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Runtime;
using System.Linq.Expressions;
using static System.Net.Mime.MediaTypeNames;
using System.Diagnostics.Eventing.Reader;
using System.Runtime.CompilerServices;
using System.ComponentModel;
using System.Xml.Schema;
using System.Configuration;
using System.Data;
using System.Runtime.InteropServices;

namespace Bankrablas
{
    internal class Seriff : VarosElem
    {
        public int hp, atk, posX, posY, prevX, prevY, aranyrogCount, varoshazaX, varoshazaY, frames;
        public List<(int x, int y)> whiskeyCords = new List<(int x, int y)>();
        private Palya palya;
        private bool varoshazaFelfedve = false;
        Random r = new Random();

        public Seriff(VarosElem[,] varos, Palya palya)
        {
            hp = 100;
            atk = r.Next(20, 36);
            this.palya = palya;
            aranyrogCount = 0;
            frames = 0;
        }

        public override string ToString()
        {
            return " S ";
        }

        public void Lathatosag()
        {
            for (int i = posX - 1; i <= posX + 1; i++)
            {
                for (int j = posY - 1; j <= posY + 1; j++)
                {
                    if (i >= 0 && i < palya.Varos.GetLength(0) && j >= 0 && j < palya.Varos.GetLength(1))
                    {
                        palya.Varos[i, j].felfedve = true;
                    }
                }
            }
        }



        public void alapMozgas()
        {
            List<(int x, int y)> path = AStarPathfinding((posX, posY),legkozelebbiFelfedetlen().Value);

            if (path != null && path.Count > 1)
            {
                (int nextX, int nextY) = path[1];
                try
                {
                    seriffMozog(nextX, nextY);
                }
                catch (Exception e)
                {
                    Console.Clear();
                    Console.WriteLine(e.Message); //csak 1 exceptiont throwol, amikor nyert a seriff mert mashogy nem tudtam megoldani (nem a legbuszkebb megoldasom) :)
                }
            }
            else
                banditatKeres();
        }

        private List<(int x, int y)> AStarPathfinding((int startX, int startY) start, (int targetX, int targetY) target)
        {
            var gScore = new Dictionary<(int x, int y), int>();
            var fScore = new Dictionary<(int x, int y), int>();
            var openSet = new List<(int x, int y)>();
            var closedSet = new HashSet<(int x, int y)>();
            var cameFrom = new Dictionary<(int x, int y), (int x, int y)>();

            openSet.Add(start);
            gScore[start] = 0; 
            fScore[start] = pontokTavolsaga(start, target);

            while (openSet.Count > 0)
            {
                var current = openSet.OrderBy(node => fScore.ContainsKey(node) ? fScore[node] : int.MaxValue)
                     .ThenBy(node => gScore.ContainsKey(node) ? gScore[node] : int.MaxValue)
                     .First();

                openSet.Remove(current);

                if (current == target)
                    return ReconstructPath(cameFrom, current); 

                closedSet.Add(current);

                foreach (var neighbor in szomszedosTeruletek(current.x, current.y))
                {
                    int tentative_gScore = gScore[current] + 1;

                    if (!gScore.ContainsKey(neighbor) || tentative_gScore < gScore[neighbor])
                    {
                        cameFrom[neighbor] = current;
                        gScore[neighbor] = tentative_gScore;
                        fScore[neighbor] = gScore[neighbor] + pontokTavolsaga(neighbor, target);

                        if (closedSet.Contains(neighbor))
                            continue;

                        if (!openSet.Contains(neighbor))
                            openSet.Add(neighbor);
                    }
                }
            }

            Debug.WriteLine("A* found no path.");
            return null;
        }
        private int pontokTavolsaga((int x, int y) a, (int x, int y) b)
        {
            return Math.Abs(a.x - b.x) + Math.Abs(a.y - b.y);
        }
        private List<(int x, int y)> ReconstructPath(Dictionary<(int x, int y), (int x, int y)> cameFrom, (int x, int y) current)
        {
            var totalPath = new List<(int x, int y)> { current };
            while (cameFrom.ContainsKey(current))
            {
                current = cameFrom[current];
                totalPath.Insert(0, current);
            }
            return totalPath;
        }




        //BFS
        private (int x, int y)? legkozelebbiFelfedetlen()
        {
            Queue<(int x, int y)> queue = new Queue<(int x, int y)>();
            var latogatott = new HashSet<(int x, int y)>();

            queue.Enqueue((posX, posY));
            latogatott.Add((posX, posY));

            while (queue.Count > 0)
            {
                (int x, int y) = queue.Dequeue();
                if (!palya.Varos[x, y].felfedve)
                    return (x, y);

                List<(int x, int y)> neighbors = szomszedosTeruletek(x, y);
                foreach (var neighbor in neighbors)
                    if (!queue.Contains(neighbor))
                    {
                        queue.Enqueue(neighbor);
                        latogatott.Add(neighbor);
                    }
            }

            return null;
        }
        private List<(int x, int y)> szomszedosTeruletek(int x, int y)
        {
            List<(int x, int y)> neighbors = new List<(int x, int y)>();

            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    if (j == 0 && i == 0)
                        continue;

                    if (x+i >= 0 && x+i < palya.Varos.GetLength(0) && y+j >= 0 && y+j < palya.Varos.GetLength(1))
                        if(palya.Varos[x + i, y + j].GetType() != typeof(Barikad))
                            neighbors.Add((x+i, y+j));
                }
            }

            return neighbors;
        }


        private void seriffMozog(int nextX, int nextY)
        {
            if (nextX >= 0 && nextX < palya.Varos.GetLength(0) && nextY >= 0 && nextY < palya.Varos.GetLength(1)
                && palya.Varos[nextX, nextY] is Ground)
            {
                palya.Varos[posX, posY] = new Ground();
                palya.Varos[posX, posY].felfedve = true;

                posX = nextX;
                posY = nextY;

                palya.Varos[posX, posY] = this;
            }
            else //ha nem ground a legkozelebbi felfedetlen, akkor mozogjon el valahova mivel csak groundra lephet
            {
                int k = 0;
                (int x, int y)[] kords=new (int x, int y)[8];
                for (int i = -1; i <= 1; i++)
                    for (int j = -1; j <= 1; j++)
                        if (posX+i >= 0 && posX+i < palya.Varos.GetLength(0) && posY+j >= 0 && posY+j < palya.Varos.GetLength(1) && !(i == 0 && j == 0) && palya.Varos[posX+i, posY+j] is Ground)
                        {
                            kords[k] = (i, j);
                            k++;
                        }

                (int x, int y) = kords[r.Next(0, kords.Length)];

                palya.Varos[posX, posY] = new Ground();
                palya.Varos[posX, posY].felfedve = true;

                posX = posX+x;
                posY = posY+y;

                palya.Varos[posX, posY] = this;
            }

            palya.Update();
            latEItemet();
            frames++;
            if (frames % 1.5 == 0)
            {
                foreach (var bandita in palya.Banditak)
                    bandita.banditaMove();
            }
            if (aranyrogCount == 5 && varoshazaFelfedve)
                varoshazaraMegy();
            else if (hp <= 50 && whiskeyCords.Count > 0)
                whiskeytKeres();
            else if (hp < 1)
            {
                Console.Clear();
                Console.WriteLine("a seriff meghalt");
            }
            else
                alapMozgas();
        }
        private void latEItemet()
        {
            for (int i = posX - 1; i <= posX + 1; i++)
            {
                for (int j = posY - 1; j <= posY + 1; j++)
                {
                    if (i >= 0 && i < palya.Varos.GetLength(0) && j >= 0 && j < palya.Varos.GetLength(1))
                    {
                        if (palya.Varos[i, j] is Bandita bandita)
                            banditatTalalt(bandita, i, j);
                        else if (palya.Varos[i, j] is Aranyrog)
                        {
                            palya.Varos[i, j] = new Ground();
                            aranyrogCount++;
                        }
                        else if (palya.Varos[i, j] is Whiskey)
                        {
                            if(!whiskeyCords.Contains((i, j)))
                                whiskeyCords.Add((i, j));
                            if (hp <= 50)
                            {
                                palya.Varos[i, j] = new Ground();
                                hp += 50;
                                palya.ujWhiskey();
                                whiskeyCords.Remove((i, j));
                            }
                            else
                                continue;
                        }
                        else if (palya.Varos[i, j] is Varoshaza)
                        {
                            if (aranyrogCount == 5)
                                throw new Exception("A seriff nyert!");
                            else
                            {
                                varoshazaX = i;
                                varoshazaY = j;
                                varoshazaFelfedve = true;
                                continue;
                            }
                        }
                    }
                }
            }
        }
        private void banditatTalalt(Bandita bandita, int i , int j)
        {
            while (hp > 0 || bandita.hp > 0)
            { 
                bandita.hp -= atk;
                hp -= r.Next(4, 15);
                System.Threading.Thread.Sleep(200);
                frames++;
                if (bandita.hp <= 0)
                {
                    if (bandita.aranyrogCount > 0)
                        aranyrogCount += bandita.aranyrogCount;

                    palya.Banditak.Remove(palya.Banditak.FirstOrDefault(a => a.posX == i && a.posY == j));
                    Ground g=new Ground();
                    g.felfedve = true;
                    palya.Varos[i, j] = g;
                    break;
                }
                else if (hp <= 0)
                {
                    Console.Clear();
                    Console.WriteLine("A seriff meghalt");
                    break;
                }
            }

            if (hp <= 50 && whiskeyCords.Count >= 1)
                whiskeytKeres();
            else if(hp>0)
                alapMozgas();
        }
        private void whiskeytKeres()
        {
            (int targetX, int targetY)? target = legKozelebbiWhiskey();

            if (target.HasValue)
            {
                List<(int x, int y)> path = AStarPathfinding((posX, posY), target.Value);

                if (path.Count > 0)
                {
                    (int nextX, int nextY) = path[1];
                    seriffMozog(nextX, nextY);
                }
            }
        }
        private (int targetX, int targetY)? legKozelebbiWhiskey()
        {
            if (whiskeyCords == null || whiskeyCords.Count == 0)
            {
                alapMozgas();
                return null;
            }

            (int x, int y) closestWhiskey = whiskeyCords[0];
            int minDistance = pontokTavolsaga((posX, posY), (closestWhiskey.x, closestWhiskey.y));

            foreach (var whiskey in whiskeyCords)
            {
                int distance = pontokTavolsaga((posX, posY), (whiskey.x, whiskey.y));
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestWhiskey = whiskey;
                }
            }

            return closestWhiskey;
        }
        private void varoshazaraMegy()
        {
            List<(int x, int y)> path = AStarPathfinding((posX, posY), (varoshazaX, varoshazaY));

            if (path.Count > 1)
            {
                (int nextX, int nextY) = path[1];
                seriffMozog(nextX, nextY);
            }
        }

        private void banditatKeres()
        {
            Queue<(int x, int y)> queue = new Queue<(int x, int y)>();
            (int x, int y) banditaLocation = (0, 0);

            queue.Enqueue((posX, posY));

            while (queue.Count > 0)
            {
                (int x, int y) = queue.Dequeue();
                if (palya.Varos[x, y] is Bandita)
                    banditaLocation = (x, y);

                List<(int x, int y)> neighbors = szomszedosTeruletek(x, y);
                foreach (var neighbor in neighbors)
                {
                    if (!queue.Contains(neighbor))
                        queue.Enqueue(neighbor);
                }
            }


            List<(int x, int y)> path = AStarPathfinding((posX, posY), (banditaLocation.x, banditaLocation.y));

            if (path.Count > 1)
            {
                (int nextX, int nextY) = path[1];
                seriffMozog(nextX, nextY);
            }
        }
    }
}
