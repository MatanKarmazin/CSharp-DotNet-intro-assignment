using System;

namespace Ex01_04
{
    public class StringStatictics
    {
        public static bool IsPalindrome(string i_StringFromUser)
        {
            bool v_IsPalindrome = false;

            if (i_StringFromUser.Length <= 1)
            {
                v_IsPalindrome = true;
            }
            else if (i_StringFromUser[0] == i_StringFromUser[i_StringFromUser.Length - 1])
            {
                string innerString = i_StringFromUser.Substring(1, i_StringFromUser.Length - 2);
                v_IsPalindrome = IsPalindrome(innerString);
            }

            return v_IsPalindrome;
        }

        public static void HowManyLowerCase(string i_StringFromUser)
        {
            int lowerCaseCounter = 0;

            for (int i = 0; i < i_StringFromUser.Length; i++)
            {
                if (i_StringFromUser[i] == char.ToLower(i_StringFromUser[i]))
                {
                    lowerCaseCounter++;
                }
            }

            Console.WriteLine(string.Format("Number of lower case letters: {0}", lowerCaseCounter));
        }

        public static void IsDevisibleBy3(string i_StringFromUser)
        {
            long number = 0;

            for (int i = i_StringFromUser.Length - 1; i >= 0; i--)
            {
                number += i_StringFromUser[i] - '0';
            }

            Console.WriteLine(string.Format("Is it devisible by 3?: {0}", number % 3 == 0 ? "Yes" : "No"));
        }

        public static void IsInAcseningOrder(string i_StringFromUser)
        {
            bool v_IsInAscendingOrder = true;

            for (int i = 1; i < i_StringFromUser.Length; i++)
            {
                if (i_StringFromUser[i - 1] > i_StringFromUser[i])
                {
                    v_IsInAscendingOrder = false;
                    break;
                }
            }

            Console.WriteLine(string.Format("is the string in ascending order: {0}", v_IsInAscendingOrder ? "Yes" : "No"));
        }

        public static void PrintStringStatistics(string i_StringFromUser)
        {
            bool v_MadeOfNumbersOnly = false;
            bool v_MadeOfCharsOnly = false;
            int charCounter = 0;
            int digitCounter = 0;

            for (int i = 0; i < i_StringFromUser.Length; i++)
            {
                if ('0' <= i_StringFromUser[i] && i_StringFromUser[i] <= '9')
                {
                    digitCounter++;
                }
                else
                {
                    charCounter++;
                }
            }

            if (digitCounter == i_StringFromUser.Length)
            {
                v_MadeOfNumbersOnly = true;
            }
            if (charCounter == i_StringFromUser.Length)
            {
                v_MadeOfCharsOnly = true;
            }

            Console.WriteLine(string.Format("is it palindrome: {0}", IsPalindrome(i_StringFromUser.ToLower()) ? "Yes" : "No"));

            if (v_MadeOfNumbersOnly)
            {
                IsDevisibleBy3(i_StringFromUser);
            }
            if (v_MadeOfCharsOnly)
            {
                HowManyLowerCase(i_StringFromUser);
                IsInAcseningOrder(i_StringFromUser.ToLower());
            }
        }
    }
}