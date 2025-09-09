namespace Opgave1;

public class Opgave1
{
    public static string SimpleCodeLock(int a, int b, int c, int d)
    {
        int[] numbers = {a, b, c, d};
        int[] results = new int[4];
    
        // Første transformation
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] % 2 == 0)  // Hvis lige tal
            {
                results[i] = numbers[i] * 3;
            }
            else  // Hvis ulige tal
            {
                results[i] = numbers[i] + 5;
            }
        }
    
        // Anden transformation
        int sum = 0;
        for (int i = 0; i < results.Length; i++)
        {
            sum += results[i];
        }
    
        // Find det største tal
        int maxValue = results[0];
        for (int i = 1; i < results.Length; i++)
        {
            if (results[i] > maxValue)
            {
                maxValue = results[i];
            }
        }
    
        // Beregn final digits
        int digit1 = (sum % 100) / 10;  // Tierne fra sum
        int digit2 = sum % 10;          // Enerne fra sum
        int digit3 = maxValue % 10;     // Enerne fra max værdi
        int digit4 = (a + b + c + d) % 10;  // Sum af originale tal
    
        return digit1.ToString() + digit2.ToString() + digit3.ToString() + digit4.ToString();
    }
}