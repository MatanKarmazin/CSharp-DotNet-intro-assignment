using System;

namespace Ex01_04
{
    public class GetInputFromUser
    {
        public static string GettingAndValidatingInput()
        {
            string userInput = string.Empty;
            bool v_IsValid = false;

            Console.WriteLine("Please enter a string with exactly 10 characters: ");

            while (!v_IsValid)
            {
                userInput = Console.ReadLine();
                if (userInput != null && userInput.Length == 10)
                {
                    v_IsValid = true;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a string with exactly 10 characters");
                }
            }

            return userInput;
        }
    }
}
