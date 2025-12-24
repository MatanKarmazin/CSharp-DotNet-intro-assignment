using System;

namespace Ex01_05
{
    public class GetInputFromUser
    {
        public static string GetNumberFromUser()
        {
            string validNumber = string.Empty;
            bool v_IsValid = false;

            Console.WriteLine("Please enter an integer with exactly 7 digits: ");

            while (!v_IsValid)
            {
                string userInput = Console.ReadLine();
                int parsedNumber;
                bool parseSucceeded = int.TryParse(userInput, out parsedNumber);

                if (parseSucceeded && userInput.Length == 7)
                {
                    validNumber = userInput;
                    v_IsValid = true;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter an integer with exactly 7 digits: ");
                }
            }

            return validNumber;
        }
    }
}