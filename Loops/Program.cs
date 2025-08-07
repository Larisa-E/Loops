namespace Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Multiplication table
            PrintMultiplicationTable();

            // The biggest number 
            int[] arr1 = { 190, 291, 145, 209, 280, 200 };
            int[] arr2 = { -9, -2, -7, -8, -4 };
            Console.WriteLine(TheBiggestNumber(arr1)); // output: 291
            Console.WriteLine(TheBiggestNumber(arr2)); // output: -2

            // Two 7s next to each other 
            int[] arr3 = { 8, 2, 5, 7, 9, 0, 7, 7, 3, 1 };
            int[] arr4 = { 9, 4, 5, 3, 7, 7, 7, 3, 2, 5, 7, 7 };
            Console.WriteLine(Two7sNextToEachOther(arr3)); // output: 1
            Console.WriteLine(Two7sNextToEachOther(arr4)); // output: 3

            // Three increasing adjacent
            int[] arr5 = { 45, 23, 44, 68, 65, 70, 80, 81, 82 };
            int[] arr6 = { 7, 3, 5, 8, 9, 3, 1, 4 };
            Console.WriteLine(ThreeIncreasingAdjacent(arr5)); // output: True
            Console.WriteLine(ThreeIncreasingAdjacent(arr6)); // output: False

            // Sieve of Eratosthenes 
            var primes = SieveOfEratosthenes(30);
            Console.WriteLine(string.Join(", ", primes)); // output: 2, 3, 5, 7, 11, 13, 17, 19, 23, 29

            // Extract string M
            Console.WriteLine(ExtractString("##abc##def")); // abc
            Console.WriteLine(ExtractString("12####78")); // empty
            Console.WriteLine(ExtractString("gar##d#en")); // empty
            Console.WriteLine(ExtractString("++##--##++")); // --

            // Full sequence of letters M
            Console.WriteLine(FullSequenceOfLetters("ds")); // defghijklmnopqrs
            Console.WriteLine(FullSequenceOfLetters("or")); // opqr

            // Sum and average
            Console.WriteLine(SumAndAverage(11, 66)); // Sum: 2156, Average: 38.5
            Console.WriteLine(SumAndAverage(-10, 0)); // Sum: -55, Average: -5

            // Draw triangle
            DrawTriangle(); 

            // To the power of
            Console.WriteLine(ToThePowerOf(-2, 3)); // output: -8
            Console.WriteLine(ToThePowerOf(5, 5)); // output: 3125
        }

        // Multiplication table
        static void PrintMultiplicationTable() // This method prints a multiplication table from 1 to 10
            {
                for (int i = 1; i <= 10; i++) // Outer loop for each multiplier
                {
                    for (int j = 1; j <= 10; j++) // Inner loop for each multiplicand
                    {
                        Console.Write($"{i * j,4}"); // Print the product, formatted to take up 4 spaces
                    }
                    Console.WriteLine(); // Move to the next line after printing one row of the table
                }
            }

        // The biggest number 
        static int TheBiggestNumber(int[] arr) // This method finds the biggest number in an array
        {
            int max = arr[0];
            foreach (int num in arr) // Iterate through each number in the array
            {
                if (num > max) // If the current number is greater than the current maximum
                    max = num; // Update the maximum
            }
            return max;
        }

        // Two 7s next to each other 
        static int Two7sNextToEachOther(int[] arr) // This method counts how many times two 7s appear next to each other in the array
        {
            int count = 0;
            for (int i = 0; i < arr.Length - 1; i++) //
            {
                if (arr[i] == 7 && arr[i + 1] == 7) // Check if the current element and the next one are both 7
                {
                    count++;
                }
            }
            return count;
        }

        // Three increasing adjacent
        static bool ThreeIncreasingAdjacent(int[] arr)
        {
            for (int i = 0; i < arr.Length - 2; i++)
            {
                if (arr[i + 1] == arr[i] + 1 && arr[i + 2] == arr[i + 1] + 1) // Check if the next two elements are consecutive and increasing by 1
                {
                    // If we find three adjacent numbers that are increasing, we return true
                    return true;
                }
            }
            return false;
        }

        // Sieve of Eratosthenes 
        static List<int> SieveOfEratosthenes(int n)
        {
            // a boolean array to mark non-primes and collects primes at the end
            var isPrime = new bool[n + 1];
            for (int i = 2; i <= n; i++)
                isPrime[i] = true;

            for (int i = 2; i * i <= n; i++)
            {
                if (isPrime[i])
                {
                    for (int j = i * i; j <= n; j += i)
                        isPrime[j] = false;
                }
            }

            //  return a List<int> of primes in [2, n)
            var primes = new List<int>();
            for (int i = 2; i < n; i++)
            {
                if (isPrime[i])
                    primes.Add(i);
            }
            return primes;
        }
        // Extract string M
        static string ExtractString(string input)
        {
            int first = input.IndexOf("##");
            if (first == -1) // If "##" is not found, return empty string
            {
                return string.Empty;
            }
            int second = input.IndexOf("##", first + 2);
            if (second == -1) // If the second "##" is not found, return empty string
            {
                return string.Empty;
            }
            string between = input.Substring(first + 2, second - first - 2); // Extract the string between the two "##"
            if (between.Contains('#')) // If the extracted string contains any '#', return empty string
            {
                return string.Empty;
            }
            else // Otherwise, return the extracted string
            {
                return between;
            }
        }

        // Full sequence of letters M
        static string FullSequenceOfLetters(string input)
        {
            if (input == null || input.Length != 2)
            {
                return string.Empty; // Return empty if input is invalid
            }
            
            char start = input[0];
            char end = input[1];

            if (start > end || !char.IsLetter(start) || !char.IsLetter(end))
            {
                return string.Empty; // Return empty if start is greater than end
            }
            var sb = new System.Text.StringBuilder(); 
            for (char c = start; c <= end; c++)
            {
                sb.Append(c); // Append the letter to the StringBuilder
            }
            return sb.ToString(); // Return the full sequence of letters from start to end
        }

        // Sum and average
        static string SumAndAverage(int n, int m)
        {
            int sum = 0;
            int count = m - n + 1; // Calculate the number of integers in the range
            for (int i = n; i <= m; i++)
            {
                sum += i; // Calculate the sum of all integers from a to b
            }
            double average = (double)sum / count; // Calculate the average
            // If average is a whole number, print as integer, else as double
            if (average == (int)average)
                return $"Sum: {sum}, Average: {(int)average}";
            else
                return $"Sum: {sum}, Average: {average}";
        }

        // Draw triangle
        static void DrawTriangle()
        {
            int height = 10; 
            for (int i = 1; i <= height; i++) // Loop through each row
            {
                int spaces = height - i; // Calculate the number of spaces before the stars
                int stars = 2 * i - 1; // Calculate the number of stars in the current row
                Console.WriteLine(new string(' ', spaces) + new string('*', stars)); // Print spaces followed by stars
            }
        }

        // To the power of
        static int ToThePowerOf(int baseNum, int exponent)
        {
            int result = 1; // Initialize result to 1
            for (int i = 0; i < Math.Abs(exponent); i++) // Loop through the absolute value of the exponent
            {
                result *= baseNum; // Multiply the result by the base number
            }
            if (exponent < 0) // If the exponent is negative, return the reciprocal
                return 0; // Return the reciprocal of the result
            return result;
        }   
    }
}

