# MineSweeper

A console Minesweeper game written in C#.

## Features

- 9x9 board with 10 randomly placed mines
- The first opened cell is never a mine
- Empty areas open automatically
- Flagging, with a counter for remaining flags
- A different color for each number
- Input validation with clear error messages

## Requirements

- .NET 8 SDK or later

## How to Run

```
git clone https://github.com/KULLANICI_ADIN/MineSweeper.git
cd MineSweeper
dotnet run
```

## How to Play

| Command | Action | Example |
|---|---|---|
| `a row col` | Open a cell | `a 5 5` |
| `f row col` | Place or remove a flag | `f 1 3` |

Rows and columns go from 1 to 9. A flagged cell cannot be opened until its flag is removed.

Each number shows how many mines are in the surrounding cells. Open all 71 safe cells to win. If you open a mine, you lose.

## Project Structure

- `Program.cs`: game loop and user input
- `Board.cs`: mine placement, moves, flags and drawing
- `Cell.cs`: state of a single cell