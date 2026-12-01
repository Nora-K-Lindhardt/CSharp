int width = 10;
int height = 8;

char[,] board = new char[height, width];

int playerX = 2;
int playerY = 2;

int winX = 7;
int winY = 5;

// Create the board
for (int y = 0; y < height; y++)
{
    for (int x = 0; x < width; x++)
    {
        if (y == 0 || y == height - 1 ||
            x == 0 || x == width - 1)
        {
            board[y, x] = '+';
        }
        else
        {
            board[y, x] = '.';
        }
    }
}

while (true)
{
    // Clear the board
    for (int y = 1; y < height - 1; y++)
    {
        for (int x = 1; x < width - 1; x++)
        {
            board[y, x] = '.';
        }
    }

    // Put player and winning point on the board
    board[playerY, playerX] = 'P';
    board[winY, winX] = '@';

    // Print the board
    Console.Clear();

    for (int y = 0; y < height; y++)
    {
        for (int x = 0; x < width; x++)
        {
            Console.Write(board[y, x]);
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

    // Check if player won
    if (playerX == winX && playerY == winY)
    {
        Console.Clear();

        board[playerY, playerX] = 'P';

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                board[y,x]='@';
                Console.Write(board[y, x]);
            }

            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine("You win!");

        break;
    }
}