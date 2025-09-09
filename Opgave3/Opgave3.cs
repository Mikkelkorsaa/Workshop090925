namespace Opgave3;

public class Opgave3
{
    public static string NestedLoopCodeLock(int a, int b, int c, int d)
    {
        int[,] matrix = new int[2, 2];
        matrix[0, 0] = a;
        matrix[0, 1] = b;
        matrix[1, 0] = c;
        matrix[1, 1] = d;
    
        int totalSum = 0;
        int evenCount = 0;
        int product = 1;
    
        // Nested loops gennem matrix
        for (int row = 0; row < 2; row++)
        {
            for (int col = 0; col < 2; col++)
            {
                int current = matrix[row, col];
                totalSum += current;
            
                if (current % 2 == 0)
                {
                    evenCount++;
                    product *= 2;
                }
                else
                {
                    product *= current % 5;  // Kun de sidste cifre hvis ulige
                }
            
                // Opdater matrix værdien
                if (row == col)  // Diagonal elementer
                {
                    matrix[row, col] = current + 3;
                }
                else  // Off-diagonal elementer
                {
                    matrix[row, col] = current - 1;
                }
            }
        }
    
        // Beregn nye summer efter opdatering
        int newSum = 0;
        int diagonalSum = 0;
    
        for (int row = 0; row < 2; row++)
        {
            for (int col = 0; col < 2; col++)
            {
                newSum += matrix[row, col];
            
                if (row == col)
                {
                    diagonalSum += matrix[row, col];
                }
            }
        }
    
        // Beregn final kode
        int digit1 = totalSum % 10;           // Original sum
        int digit2 = evenCount;               // Antal lige tal (0-4)
        int digit3 = (product % 100) / 10;    // Tierne fra product
        int digit4 = (newSum - diagonalSum) % 10;  // Forskel
    
        return digit1.ToString() + digit2.ToString() + digit3.ToString() + digit4.ToString();
    }
}