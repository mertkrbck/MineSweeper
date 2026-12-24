using System;
using System.Collections.Generic;
using System.Text;

namespace MineSweeper
{
    internal class Board
    {
        Random rd = new Random();
        Cell[,] cells = new Cell[9, 9];

        public int flagCount;
        public int cellCount;
        public bool firstMove = true;


        public void MakeCell()
        {

            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    Cell e = new Cell();
                    cells[i, j] = e;
                }
            }

        }

        public void PlaceMines()
        {
            int placed = 0;

            while (placed < 10)
            {
                int x = rd.Next(0,9);
                int y = rd.Next(0,9);

                if (cells[x, y].IsMined == false && cells[x,y].IsRevealed==false)
                {
                    cells[x,y].IsMined = true;
                    placed++;
                }
            }
        }

        public void CountMines()
        {

            for(int i = 0;i < 9;i++)
            {
                for(int j=0;j < 9;j++)
                {
                    if (cells[i, j].IsMined == false)
                    {
                        int number = 0;

                        for(int di  = -1; di < 2; di++)
                        {
                            for(int dj = -1; dj < 2; dj++)
                            {

                                if (di == 0 && dj == 0)
                                    continue;
                                
                                int ni = di + i;
                                int nj = dj + j;

                                if (ni < 0 || ni >= 9 || nj < 0 || nj >= 9)
                                    continue;

                                if (cells[ni, nj].IsMined == true)
                                    number++;
                            }
                        }

                        cells[i, j].NearMines = number;

                    }
                }
            }
        }

        public bool Move(int x, int y)
        {
            if (cells[x - 1, y - 1].IsFlagged)
                return true;

            if (firstMove)
            {
                cells[x-1,y-1].IsRevealed = true;   
                PlaceMines();
                CountMines();
                firstMove = false;
                return true;
            }

            else if (!firstMove)
            {

                if (cells[x - 1, y - 1].IsMined == false && cells[x - 1, y - 1].IsFlagged == false && cells[x - 1, y - 1].IsRevealed == false)
                {
                    cells[x - 1, y - 1].IsRevealed = true;
                    return true;
                }

                else if (cells[x - 1, y - 1].IsFlagged == true || cells[x - 1, y - 1].IsRevealed == true)
                    return true;

                else
                    return false;
            }
            else
                return true;
        }

        public bool Spread()
        {
            bool isOpen = false;

            for(int i = 0; i < 9; i++)
            {
                for(int j = 0; j < 9; j++)
                {
                    if (cells[i, j].IsMined == false && cells[i, j].IsRevealed == false && cells[i,j].IsFlagged==false)
                    {
                        for(int di = -1; di < 2; di++)
                        {
                            for(int dj = -1; dj < 2; dj++)
                            {
                                if (di == 0 && dj == 0)
                                    continue;

                                int ni = di + i;
                                int nj = dj + j;

                                if (ni < 0 || ni >= 9 || nj < 0 || nj >= 9)
                                    continue;

                                if (cells[ni, nj].IsRevealed == true && cells[ni,nj].NearMines==0)
                                {
                                    cells[i, j].IsRevealed = true;
                                    isOpen = true;
                                }
                            }
                        }
                    }
                }
            }
            return isOpen;
        }

        public void CellCount()
        {
            cellCount = 0;

            for(int i = 0;i < 9; i++)
            {
                for(int j = 0; j < 9; j++)
                {
                    if (cells[i,j].IsRevealed==true)
                        cellCount++;
                }
            }
        }

        public void Flag(int x, int y)
        {

            if (flagCount < 10 && cells[x-1,y-1].IsFlagged==false && cells[x-1,y-1].IsRevealed==false)
            {
                cells[x - 1, y - 1].IsFlagged = true;
                flagCount++;
            }

            else if (cells[x-1, y-1].IsFlagged == true)
            {
                cells[x - 1, y - 1].IsFlagged = false;
                flagCount--;
            }
        }

        public bool GameCondition()
        {
            if (cellCount == 71)
                return true;
            else
                return false;
        }

        public void Render()
        {
            DrawBoard(false);
            Console.Write($"\n\n Flags Remaining: {10 - flagCount}");
        }

        public void RenderFull()
        {
            DrawBoard(true);
        }

        private void DrawBoard(bool showMines)
        {
            string line = "   +---+---+---+---+---+---+---+---+---+";

            Console.WriteLine("     1   2   3   4   5   6   7   8   9  ");
            Console.WriteLine(line);

            for (int i = 0; i < 9; i++)
            {
                Console.Write($" {i + 1} |");

                for (int j = 0; j < 9; j++)
                {
                    string symbol = GetSymbol(cells[i, j], showMines);

                    Console.ForegroundColor = GetColor(symbol);
                    Console.Write($" {symbol} ");
                    Console.ResetColor();
                    Console.Write("|");
                }

                Console.WriteLine();
                Console.WriteLine(line);
            }
        }

        private string GetSymbol(Cell cell, bool showMines)
        {
            if (showMines)
                return cell.IsMined ? "M" : " ";

            if (cell.IsRevealed)
                return cell.NearMines == 0 ? " " : cell.NearMines.ToString();

            return cell.IsFlagged ? "F" : "#";
        }

        private ConsoleColor GetColor(string symbol)
        {
            switch (symbol)
            {
                case "F": return ConsoleColor.Red;
                case "1": return ConsoleColor.Green;
                case "2": return ConsoleColor.Yellow;
                case "3": return ConsoleColor.Blue;
                case "4": return ConsoleColor.Magenta;
                case "5": return ConsoleColor.Cyan;
                case "6": return ConsoleColor.DarkYellow;
                case "7": return ConsoleColor.DarkCyan;
                case "8": return ConsoleColor.DarkMagenta;
                default: return ConsoleColor.Gray;
            }
        }
    }
}