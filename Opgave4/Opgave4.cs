namespace Opgave4;

public class Opgave4
{
    public static string RecursiveCodeLock(int p, int q, int r, int s)
    {
        // Helper method til factorial
        int Factorial(int n)
        {
            if (n <= 1)
                return 1;
            return n * Factorial(n - 1);
        }
    
        // Helper method til at finde største fælles divisor
        int GCD(int a, int b)
        {
            if (b == 0)
                return a;
            return GCD(b, a % b);
        }
    
        // Helper method til at tjekke om tal er primtal
        bool IsPrime(int num)
        {
            if (num < 2) return false;
            for (int i = 2; i <= Math.Sqrt(num); i++)
            {
                if (num % i == 0) return false;
            }
            return true;
        }
    
        int[] inputs = {p, q, r, s};
        int[] results = new int[4];
    
        for (int i = 0; i < inputs.Length; i++)
        {
            int current = inputs[i];
        
            if (current <= 5)
            {
                results[i] = Factorial(current) % 100;
            }
            else if (IsPrime(current))
            {
                results[i] = current * 2;
            }
            else
            {
                // Find GCD med det forrige tal
                int prevIndex = i == 0 ? inputs.Length - 1 : i - 1;
                results[i] = GCD(current, inputs[prevIndex]);
            }
        }
    
        // Beregn endelige cifre
        int sum = 0;
        int product = 1;
    
        for (int i = 0; i < results.Length; i++)
        {
            sum += results[i];
            product *= (results[i] % 10);  // Kun det sidste ciffer
        }
    
        int digit1 = results[0] % 10;
        int digit2 = results[1] % 10;
        int digit3 = (sum / 10) % 10;     // Tierne fra sum
        int digit4 = product % 10;        // Enerne fra product
    
        return digit1.ToString() + digit2.ToString() + digit3.ToString() + digit4.ToString();
    }
}