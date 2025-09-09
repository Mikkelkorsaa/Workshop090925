namespace Opgave5;

public class Opgave5
{
    public static string CollectionCodeLock(int a, int b, int c, int d)
    {
        List<int> numbers = new List<int> {a, b, c, d};
        List<int> squares = new List<int>();
        List<int> filtered = new List<int>();
    
        // Beregn squares og fyld squares list
        foreach (int num in numbers)
        {
            int square = num * num;
            squares.Add(square);
        }
    
        // Filter: tag kun squares der er deleligt med 4
        foreach (int square in squares)
        {
            if (square % 4 == 0)
            {
                filtered.Add(square);
            }
        }
    
        // Konverter til strings og analysér
        List<string> stringNumbers = new List<string>();
        int totalDigits = 0;
    
        foreach (int num in filtered)
        {
            string str = num.ToString();
            stringNumbers.Add(str);
            totalDigits += str.Length;
        }
    
        // Find det længste tal som string
        string longest = "";
        foreach (string str in stringNumbers)
        {
            if (str.Length > longest.Length)
            {
                longest = str;
            }
        }
    
        // Beregn ciffer sum af longest
        int digitSum = 0;
        foreach (char digit in longest)
        {
            digitSum += int.Parse(digit.ToString());
        }
    
        // Count operations
        int evenCount = 0;
        int oddCount = 0;
    
        foreach (int num in filtered)
        {
            if (num % 2 == 0)
                evenCount++;
            else
                oddCount++;
        }
    
        // Beregn final kode
        int digit1 = filtered.Count;              // Antal elementer i filtered
        int digit2 = totalDigits % 10;            // Total antal cifre
        int digit3 = digitSum % 10;               // Ciffer sum af longest
        int digit4 = (evenCount * 2 + oddCount) % 10;  // Weighted count
    
        return digit1.ToString() + digit2.ToString() + digit3.ToString() + digit4.ToString();
    }
}