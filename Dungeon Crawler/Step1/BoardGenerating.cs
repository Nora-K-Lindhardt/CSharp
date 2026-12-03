int width = 10;
int height = 8;

char[,] board = new char[width, height];

int playerX = 2;
int playerY = 2;

int winX = 7;
int winY = 5;

// Create the board
for (int y = 0; y < height; y++)
{
    for (int x = 0; x < width; x++)
    {
        if (x == 0 || x == width - 1 ||
            y == 0 || y == height - 1)
        {
            board[x, y] = '+';
        }
        else
        {
            board[x, y] = '.';
        }
    }
}

while (true)
{
    // Print the board
    Console.Clear();

    for (int y = 0; y < height; y++)
    {
        for (int x = 0; x < width; x++)
        {
            if (x == playerX && y == playerY)
            {
                Console.Write('P');
            }
            else if (x == winX && y == winY)
            {
                Console.Write('@');
            }
            else
            {
                Console.Write(board[x, y]);
            }
        }

        Console.WriteLine();
    }

    Console.WriteLine();
    Console.WriteLine("Use arrow keys to move.");

    // Get input
    ConsoleKey key = Console.ReadKey(true).Key;

    // Calculate new position
    int newX = playerX;
    int newY = playerY;

    switch (key)
    {
        case ConsoleKey.UpArrow:
            newY--;
            break;

        case ConsoleKey.DownArrow:
            newY++;
            break;

        case ConsoleKey.LeftArrow:
            newX--;
            break;

        case ConsoleKey.RightArrow:
            newX++;
            break;
    }

    // Check if the new position is inside the board
    if (newX > 0 && newX < width - 1 &&
        newY > 0 && newY < height - 1)
    {
        playerX = newX;
        playerY = newY;
    }

    // Check if player reached the winning point
    if (playerX == winX && playerY == winY)
    {
        Console.Clear();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (x == playerX && y == playerY)
                {
                    Console.Write('P');
                }
                else if (x == winX && y == winY)
                {
                    Console.Write('@');
                }
                else
                {
                    Console.Write(board[x, y]);
                }
            }

            Console.WriteLine();
        }


    
        Console.WriteLine();
        Console.WriteLine("You win!");
        Console.WriteLine();
        
        break;
    }
}