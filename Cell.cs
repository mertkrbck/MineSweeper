using System;
using System.Collections.Generic;
using System.Text;

namespace MineSweeper
{
    internal class Cell
    {
        public bool IsMined;
        public bool IsRevealed;
        public bool IsFlagged;
        public int NearMines;
    }
}
