public class Methods
{
    
    public static void CreateBoard()
    {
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
    }
}