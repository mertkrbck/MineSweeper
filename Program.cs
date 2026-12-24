namespace MineSweeper
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool game = true;
            string error = "";                      

            Board board = new Board();
            board.MakeCell();

            while (game)
            {
                ClearScreen();
                board.Render();

                if (error != "")
                {
                    Console.WriteLine($"\n\n {error}");
                    error = "";
                }

                Console.Write("\n\n Please state your action: ");
                string choice = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(choice))
                {
                    error = "Empty input.";
                    continue;
                }

                string[] parts = choice.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 3)
                {
                    error = "Format: a row col  or  f row col";
                    continue;
                }

                if (parts[0] != "a" && parts[0] != "f")
                {
                    error = "Action must be 'a' or 'f'.";
                    continue;
                }

                if (!int.TryParse(parts[1], out int x) || !int.TryParse(parts[2], out int y))
                {
                    error = "Row and column must be numbers.";
                    continue;
                }

                if (x < 1 || x > 9 || y < 1 || y > 9)
                {
                    error = "Row and column must be between 1 and 9.";
                    continue;
                }

                if (parts[0] == "a")
                {
                    game = board.Move(x, y);

                    if (!game)
                    {
                        ClearScreen();
                        board.RenderFull();
                        Console.WriteLine("\n\n You Lost!");
                    }
                }
                else if (parts[0] == "f")
                {
                    board.Flag(x, y);
                }

                while (board.Spread()) ;

                board.CellCount();

                if (board.GameCondition())
                {
                    game = false;

                    ClearScreen();
                    board.RenderFull();
                    Console.WriteLine("\n\n You Win!");
                }
            }

            Console.ReadKey();
        }

        static void ClearScreen()
        {
            Console.Clear();
            Console.Write("\u001b[3J");
            Console.Clear();
        }
    }
}
