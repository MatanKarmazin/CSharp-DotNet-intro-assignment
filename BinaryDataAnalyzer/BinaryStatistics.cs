using System;
using System.Text;

namespace Ex01_01
{
    class BinaryStatistics
    {
        static string printArrayHandler(string[] i_Array)
        {
            StringBuilder output = new StringBuilder();
            bool v_HasItems = false;

            for (int i = 0; i < i_Array.Length; i++)
            {
                if (i_Array[i] != null)
                {
                    if (!v_HasItems)
                    {
                        output.Append("(");
                        v_HasItems = true;
                    }
                    else
                    {
                        output.Append(", ");
                    }

                    output.Append(i_Array[i]);
                }
            }

            if (v_HasItems)
            {
                output.Append(")");
            }
            else
            {
                output.Clear();
            }

            return output.ToString();
        }

        public static string ConvertDecimalToBinary(int i_DecimalNumber)
        {
            StringBuilder binary = new StringBuilder(8);

            for (int bitIndex = 7; bitIndex >= 0; bitIndex--)
            {
                int currentBit = (i_DecimalNumber >> bitIndex) & 1;
                binary.Append(currentBit == 1 ? '1' : '0');
            }

            return binary.ToString();
        }

        static int binaryStringToDecimal(string i_Binary)
        {
            int decimalValue = 0;

            for (int i = 0; i < i_Binary.Length; i++)
            {
                if (i_Binary[i] == '1')
                {
                    decimalValue += (int)Math.Pow(2, (i_Binary.Length - 1) - i);
                }
            }

            return decimalValue;
        }

        public static void DecimalAscendingOrder(int[] i_DecimalArray)
        {
            Array.Sort(i_DecimalArray);
            StringBuilder output = new StringBuilder("Decimal numbers in ascending order: ");

            for (int i = 0; i < i_DecimalArray.Length; i++)
            {
                output.Append(i_DecimalArray[i]);
                output.Append(" (");
                output.Append(ConvertDecimalToBinary(i_DecimalArray[i]));
                output.Append("), ");
            }

            if (output.Length > 2)
            {
                output.Length -= 2;
            }

            Console.WriteLine(output.ToString());
        }

        public static void AverageOfDecimalNumbers(int[] i_DecimalArray)
        {
            float average = 0;

            for (int i = 0; i < i_DecimalArray.Length; i++)
            {
                average += i_DecimalArray[i];
            }

            average /= i_DecimalArray.Length;

            Console.WriteLine("Average: {0:F2}", average);
        }

        public static void ShortestBitSequence(string[] i_BinaryArray)
        {
            int shortestSequence = 8;
            StringBuilder selectedStrings = new StringBuilder();

            for (int i = 0; i < i_BinaryArray.Length; i++)
            {
                int currentLength = 1;
                int shortestInString = 8;

                for (int j = 1; j < i_BinaryArray[i].Length; j++)
                {
                    if (i_BinaryArray[i][j - 1] == i_BinaryArray[i][j])
                    {
                        currentLength++;
                    }
                    else
                    {
                        if (currentLength < shortestInString)
                        {
                            shortestInString = currentLength;
                        }
                        currentLength = 1;
                    }
                }

                if (currentLength < shortestInString)
                {
                    shortestInString = currentLength;
                }

                if (shortestInString < shortestSequence)
                {
                    shortestSequence = shortestInString;
                    selectedStrings.Clear();
                    selectedStrings.Append(i_BinaryArray[i]);
                }
                else if (shortestInString == shortestSequence)
                {
                    selectedStrings.Append(", ");
                    selectedStrings.Append(i_BinaryArray[i]);
                }
            }

            Console.WriteLine(string.Format("Shortest bit sequence: {0} ({1})", shortestSequence, selectedStrings.ToString())
            );
        }

        public static void IsPalindrome(string[] i_BinaryArray)
        {
            int palindromeCount = 0;
            string[] palindromeStrings = new string[i_BinaryArray.Length];

            for (int i = 0; i < i_BinaryArray.Length; i++)
            {
                bool v_isPalindrome = true;
                int start = 0;
                int end = i_BinaryArray[i].Length - 1;
                while (start < end)
                {
                    if (i_BinaryArray[i][start] != i_BinaryArray[i][end])
                    {
                        v_isPalindrome = false;
                        break;
                    }
                    start++;
                    end--;
                }
                if (v_isPalindrome)
                {
                    palindromeStrings[palindromeCount] = i_BinaryArray[i];
                    palindromeCount++;
                }

            }

            Console.WriteLine(string.Format("Number of palindromes: {0} {1}", palindromeCount, printArrayHandler(palindromeStrings)));
        }


        public static void MaxDifferenceBetween1And0(string[] i_BinaryArray)
        {
            int maxDifference = -1;
            int bestDecimalValue = 0;
            string bestBinary = string.Empty;

            for (int i = 0; i < i_BinaryArray.Length; i++)
            {
                string currentBinary = i_BinaryArray[i];
                int numberOfZeros = 0;
                int numberOfOnes = 0;

                for (int j = 0; j < currentBinary.Length; j++)
                {
                    if (currentBinary[j] == '0')
                    {
                        numberOfZeros++;
                    }
                    else
                    {
                        numberOfOnes++;
                    }
                }

                int difference = Math.Abs(numberOfOnes - numberOfZeros);
                int currentDecimalValue = binaryStringToDecimal(currentBinary);

                if (difference > maxDifference ||
                    (difference == maxDifference && currentDecimalValue < bestDecimalValue))
                {
                    maxDifference = difference;
                    bestDecimalValue = currentDecimalValue;
                    bestBinary = currentBinary;
                }
            }

            Console.WriteLine(
                string.Format(
                    "Number with maximum difference between 1s and 0s: {0} ({1}) - difference of {2}",
                    bestDecimalValue,
                    bestBinary,
                    maxDifference));
        }



        public static void StartAndEndSameDigit(string[] i_BinaryArray)
        {
            string[] edgeMatching = new string[i_BinaryArray.Length];
            int edgeMatchingCounter = 0;

            for (int i = 0; i < i_BinaryArray.Length; i++)
            {
                string start = i_BinaryArray[i];

                if (start[0] == start[start.Length - 1])
                {
                    edgeMatching[edgeMatchingCounter] = start;
                    edgeMatchingCounter++;
                }
            }
            Console.WriteLine(string.Format("Numbers that start and end with same digit: {0} {1}", edgeMatchingCounter, printArrayHandler(edgeMatching)));
        }
    }
}