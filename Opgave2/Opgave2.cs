namespace Opgave2;

public class Opgave2
{
    public static string StringCodeLock(int w, int x, int y, int z)
    {
        // Konverter til strings
        string s1 = w.ToString();
        string s2 = x.ToString();
        string s3 = y.ToString();
        string s4 = z.ToString();
    
        int[] processed = new int[4];
        string[] strings = {s1, s2, s3, s4};
        int[] originals = {w, x, y, z};
    
        for (int i = 0; i < strings.Length; i++)
        {
            int digitSum = 0;
        
            // Sum af cifre i tallet
            foreach (char digit in strings[i])
            {
                digitSum += int.Parse(digit.ToString());
            }
        
            // Switch baseret på position
            switch (i)
            {
                case 0:
                    processed[i] = digitSum * 2;
                    break;
                case 1:
                    processed[i] = digitSum + originals[i];
                    break;
                case 2:
                    processed[i] = digitSum * digitSum;
                    break;
                case 3:
                    processed[i] = digitSum + 10;
                    break;
            }
        }
    
        // Sortér en kopi af processed array
        int[] sorted = new int[processed.Length];
        for (int i = 0; i < processed.Length; i++)
        {
            sorted[i] = processed[i];
        }
    
        // Simple bubble sort
        for (int i = 0; i < sorted.Length - 1; i++)
        {
            for (int j = 0; j < sorted.Length - 1 - i; j++)
            {
                if (sorted[j] > sorted[j + 1])
                {
                    int temp = sorted[j];
                    sorted[j] = sorted[j + 1];
                    sorted[j + 1] = temp;
                }
            }
        }
    
        // Find koden
        int code1 = processed[0] % 10;
        int code2 = sorted[1] % 10;        // Andet mindste tal
        int code3 = (processed[2] + processed[3]) % 10;
        int code4 = sorted[3] % 10;        // Største tal
    
        return code1.ToString() + code2.ToString() + code3.ToString() + code4.ToString();
    }
}