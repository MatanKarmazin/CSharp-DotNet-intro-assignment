using System;

namespace Ex01_01
{
    public class GetInputFromUser
    {
        public static string[] GetBinaryNumber()
        {
            Console.WriteLine("Please enter 3 binary numbers with 8 digits (press 'Enter' after each number): ");

            string[] binaryInput = new string[3];

            for (int i = 0; i < binaryInput.Length; i++)
            {
                string input = Console.ReadLine();

                while (!isValidBinary(input))
                {
                    Console.WriteLine("Input must be exactly 8 digits (containing only 0 or 1). Please try again.");
                    input = Console.ReadLine();
                }

                binaryInput[i] = input;
            }

            return binaryInput;
        }

        static bool isValidBinary(string i_Input)
        {
            bool v_IsValid = true;

            if (i_Input == null || i_Input.Length != 8)
            {
                v_IsValid = false;
            }
            else
            {
                for (int i = 0; i < i_Input.Length && v_IsValid; i++)
                {
                    if (i_Input[i] != '0' && i_Input[i] != '1')
                    {
                        v_IsValid = false;
                    }
                }
            }

            return v_IsValid;
        }

        public static int[] ConvertBinaryToDecimal(string[] i_Binary)
        {
            int[] decimalArray = new int[i_Binary.Length];

            for (int i = 0; i < i_Binary.Length; i++)
            {
                for (int j = i_Binary[i].Length - 1; j >= 0; j--)
                {
                    if (i_Binary[i][j] == '1')
                    {
                        decimalArray[i] += (int)Math.Pow(2, 7 - j);
                    }
                }
            }

            return decimalArray;
        }
    }
}