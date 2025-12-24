using System;

namespace Ex01_05
{
    public class NumberStatistics
    {
        public static void BiggerThanFirstNumber(string i_NumberFromUser)
        {
            int firstDigit = i_NumberFromUser[0] - '0';
            int biggerThanFirstCounter = 0;

            for (int i = 1; i < i_NumberFromUser.Length; i++)
            {
                int currentDigit = i_NumberFromUser[i] - '0';
                if (currentDigit > firstDigit)
                {
                    biggerThanFirstCounter++;
                }
            }

            Console.WriteLine(string.Format("Left integer: {0}. Bigger numbers than it: {1}", firstDigit, biggerThanFirstCounter));
        }

        public static void DivisibleByThree(string i_NumberFromUser)
        {
            int divisibleByThreeCounter = 0;

            for (int i = 0; i < i_NumberFromUser.Length; i++)
            {
                int digit = i_NumberFromUser[i] - '0';
                if (digit % 3 == 0)
                {
                    divisibleByThreeCounter++;
                }
            }

            Console.WriteLine(string.Format("How many integers divisible by three?: {0}", divisibleByThreeCounter));
        }

        public static void DifferenceBetweenBiggestAndSmallest(string i_NumberFromUser)
        {
            int biggestNumber = 0;
            int smallestNumber = 9;

            for (int i = 0; i < i_NumberFromUser.Length; i++)
            {
                int currentDigit = i_NumberFromUser[i] - '0';

                if (currentDigit > biggestNumber)
                {
                    biggestNumber = currentDigit;
                }

                if (currentDigit < smallestNumber)
                {
                    smallestNumber = currentDigit;
                }
            }

            int difference = biggestNumber - smallestNumber;

            Console.WriteLine(string.Format("The difference between the biggest and smallest number is: {0}", difference));
        }

        public static void MostFrequentNumber(string i_NumberFromUser)
        {
            int mostFrequentNumber = 0;
            int maxCount = 0;

            for (char digitToCheck = '0'; digitToCheck <= '9'; digitToCheck++)
            {
                int currentCount = 0;

                for (int i = 0; i < i_NumberFromUser.Length; i++)
                {
                    if (i_NumberFromUser[i] == digitToCheck)
                    {
                        currentCount++;
                    }
                }

                if (currentCount > maxCount)
                {
                    maxCount = currentCount;
                    mostFrequentNumber = digitToCheck - '0';
                }
            }

            Console.WriteLine(string.Format("The most frequent number is: {0} (appearing {1} times)", mostFrequentNumber, maxCount));
        }
    }
}