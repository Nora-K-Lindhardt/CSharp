using System.Diagnostics;
using System.Threading;

int width = 21;
int height = 14;

char[,] board = new char[width, height];

int playerX = 1;
int playerY = 1;

int score = 0;
int treasures = 3;

int playerHP = 100;
int maxPlayerHP = 100;

int[] enemyX = { 8, 13, 17 };
int[] enemyY = { 2, 7, 10 };
int[] enemyHP = { 30, 30, 30 };

int[] potionX = { 2, 12, 18 };
int[] potionY = { 11, 1, 8 };
int[] potionValue = { 5, -20, 20 };

Random random = new Random();

string message = "Use arrow keys to move.";

Stopwatch gameTimer = new Stopwatch();

bool gameStarted = false;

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

// Create dungeon barriers

// Barrier
for (int y = 1; y <= 5; y++)
{
    board[5, y] = '#';
}

// Barrier
for (int x = 5; x <= 10; x++)
{
    board[x, 5] = '#';
}

// Barrier
for (int y = 5; y <= 9; y++)
{
    board[10, y] = '#';
}

// Barrier
for (int x = 10; x <= 15; x++)
{
    board[x, 9] = '#';
}

// Barrier
for (int y = 3; y <= 9; y++)
{
    board[15, y] = '#';
}

// Barrier
for (int x = 8; x <= 15; x++)
{
    board[x, 3] = '#';
}

// Barrier
board[3, 7] = '#';
board[4, 7] = '#';
board[5, 7] = '#';

// Barrier
board[7, 10] = '#';
board[8, 10] = '#';
board[9, 10] = '#';

// Add treasures
board[3, 2] = 'T';
board[12, 2] = 'T';
board[17, 7] = 'T';

// Add enemies
board[8, 2] = 'E';
board[13, 7] = 'E';
board[17, 10] = 'E';

// Add health potions
board[2, 11] = 'H';
board[12, 1] = 'H';
board[18, 8] = 'H';

// ------------------------------------
// Randomly place the Gate
// ------------------------------------

int winX;
int winY;

int gateSide = random.Next(4);

if (gateSide == 0)
{
    // Top
    winX = random.Next(width);
    winY = 0;
}
else if (gateSide == 1)
{
    // Bottom
    winX = random.Next(width);
    winY = height - 1;
}
else if (gateSide == 2)
{
    // Left
    winX = 0;
    winY = random.Next(height);
}
else
{
    // Right
    winX = width - 1;
    winY = random.Next(height);
}

// Replace the selected '+' with G
board[winX, winY] = 'G';

// ------------------------------------
// Game loop
// ------------------------------------

while (true)
{
    Console.Clear();

    // Print the dungeon
    for (int y = 0; y < height; y++)
    {
        for (int x = 0; x < width; x++)
        {
            if (x == playerX && y == playerY)
            {
                Console.Write('P');
            }
            else
            {
                Console.Write(board[x, y]);
            }
        }

        Console.WriteLine();
    }

    // Start the timer 3 seconds after the board is displayed
    if (!gameStarted)
    {
        Thread.Sleep(3000);
        gameTimer.Start();
        gameStarted = true;
    }

    // Fixed information area
    Console.WriteLine();
    Console.WriteLine("DUNGEON CRAWLER");
    Console.WriteLine("Collect all T treasures before entering G.");
    Console.WriteLine("T = 1000 points | E = Enemy | H = Health Potion");
    Console.WriteLine($"Score: {score}    Treasures remaining: {treasures}");
    Console.WriteLine($"HP: {playerHP}/{maxPlayerHP}");
    Console.WriteLine($"Message: {message}");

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
    if (newX < 0 || newX >= width ||
        newY < 0 || newY >= height)
    {
        message = "You cannot leave the dungeon!";
        continue;
    }

    // Check if the new position is a wall
    if (board[newX, newY] == '#')
    {
        message = "You cannot walk through a wall!";
        continue;
    }

    // Check if the new position is an enemy
    if (board[newX, newY] == 'E')
    {
        // Find the enemy
        int enemyIndex = -1;

        for (int i = 0; i < enemyX.Length; i++)
        {
            if (enemyX[i] == newX && enemyY[i] == newY)
            {
                enemyIndex = i;
                break;
            }
        }

        // Combat
        int playerDamage = random.Next(10, 21);
        int enemyDamage = random.Next(5, 16);

        enemyHP[enemyIndex] -= playerDamage;
        playerHP -= enemyDamage;

        message = $"You dealt {playerDamage} damage. " +
                  $"Enemy dealt {enemyDamage} damage.";

        // Check if player died
        if (playerHP <= 0)
        {
            playerHP = 0;

            gameTimer.Stop();

            Console.Clear();

            // Print final board
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (x == playerX && y == playerY)
                    {
                        Console.Write('P');
                    }
                    else
                    {
                        Console.Write(board[x, y]);
                    }
                }

                Console.WriteLine();
            }

            Console.WriteLine();
            Console.WriteLine("DUNGEON CRAWLER");
            Console.WriteLine("Game Over!");
            Console.WriteLine($"Final score: {score}");
            Console.WriteLine($"Final HP: {playerHP}/{maxPlayerHP}");
            Console.WriteLine($"Time: {gameTimer.Elapsed.Minutes} minutes {gameTimer.Elapsed.Seconds} seconds");
            Console.WriteLine("You died.");

            break;
        }

        // Check if enemy died
        if (enemyHP[enemyIndex] <= 0)
        {
            board[newX, newY] = '.';

            playerX = newX;
            playerY = newY;

            message = $"Enemy defeated! You dealt {playerDamage} damage.";
        }

        continue;
    }

    // Move player
    playerX = newX;
    playerY = newY;

    // Check if player collected a treasure
    if (board[playerX, playerY] == 'T')
    {
        score += 1000;
        treasures--;

        board[playerX, playerY] = '.';

        message = "Treasure collected! +1000 points.";
    }

    // Check if player collected a health potion
    if (board[playerX, playerY] == 'H')
    {
        int potionIndex = -1;

        // Find the potion
        for (int i = 0; i < potionX.Length; i++)
        {
            if (potionX[i] == playerX && potionY[i] == playerY)
            {
                potionIndex = i;
                break;
            }
        }

        int oldHP = playerHP;

        playerHP += potionValue[potionIndex];

        // Make sure HP does not go above maximum
        if (playerHP > maxPlayerHP)
        {
            playerHP = maxPlayerHP;
        }

        // Check if potion reduced HP to zero or below
        if (playerHP <= 0)
        {
            playerHP = 0;

            gameTimer.Stop();

            Console.Clear();

            // Print final board
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (x == playerX && y == playerY)
                    {
                        Console.Write('P');
                    }
                    else
                    {
                        Console.Write(board[x, y]);
                    }
                }

                Console.WriteLine();
            }

            Console.WriteLine();
            Console.WriteLine("DUNGEON CRAWLER");
            Console.WriteLine("Game Over!");
            Console.WriteLine($"Final score: {score}");
            Console.WriteLine($"Final HP: {playerHP}/{maxPlayerHP}");
            Console.WriteLine($"Time: {gameTimer.Elapsed.Minutes} minutes {gameTimer.Elapsed.Seconds} seconds");
            Console.WriteLine("The potion killed you.");

            break;
        }

        if (potionValue[potionIndex] > 0)
        {
            message = $"Health potion: +{potionValue[potionIndex]} HP. " +
                      $"HP: {oldHP} -> {playerHP}";
        }
        else
        {
            message = $"Cursed potion: {potionValue[potionIndex]} HP. " +
                      $"HP: {oldHP} -> {playerHP}";
        }

        // Remove the potion
        board[playerX, playerY] = '.';

        continue;
    }

    // Check if player reached the gate
    if (board[playerX, playerY] == 'G')
    {
        if (treasures == 0)
        {
            gameTimer.Stop();

            Console.Clear();

            // Print final board
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (x == playerX && y == playerY)
                    {
                        Console.Write('P');
                    }
                    else
                    {
                        Console.Write(board[x, y]);
                    }
                }

                Console.WriteLine();
            }

            Console.WriteLine();
            Console.WriteLine("DUNGEON CRAWLER");
            Console.WriteLine("You collected all treasures!");
            Console.WriteLine($"Final score: {score}");
            Console.WriteLine($"Final HP: {playerHP}/{maxPlayerHP}");
            Console.WriteLine($"Time: {gameTimer.Elapsed.Minutes} minutes {gameTimer.Elapsed.Seconds} seconds");
            Console.WriteLine("You found the gate!");
            Console.WriteLine("You win!");

            break;
        }
        else
        {
            message = $"You cannot exit yet! " +
                      $"You still need {treasures} treasure(s).";
        }
    }
}