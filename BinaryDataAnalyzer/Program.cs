using System;

namespace Ex01_01
{
    class Program
    {
        static void Main()
        {
            string[] binaryNumbers = GetInputFromUser.GetBinaryNumber();
            int[] decimalNumbers = GetInputFromUser.ConvertBinaryToDecimal(binaryNumbers);
            BinaryStatistics.DecimalAscendingOrder(decimalNumbers);
            BinaryStatistics.AverageOfDecimalNumbers(decimalNumbers);
            BinaryStatistics.ShortestBitSequence(binaryNumbers);
            BinaryStatistics.IsPalindrome(binaryNumbers);
            BinaryStatistics.MaxDifferenceBetween1And0(binaryNumbers);
            BinaryStatistics.StartAndEndSameDigit(binaryNumbers);
        }
    }
}