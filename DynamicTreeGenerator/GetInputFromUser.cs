using System;

namespace Ex01_03
{
    public class GetInputFromUser
    {
        public static int GetTreeHeight()
        {
            int treeHeight = 0;
            bool v_IsValid = false;

            Console.WriteLine("Please enter tree height (an integer between 4 and 15): ");

            while (!v_IsValid)
            {
                string userInput = Console.ReadLine();
                int parsedNumber;
                bool parseSucceeded = int.TryParse(userInput, out parsedNumber);

                if (parseSucceeded && parsedNumber >= 4 && parsedNumber <= 15)
                {
                    treeHeight = parsedNumber;
                    v_IsValid = true;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter an integer between 4 and 15:");
                }
            }

            return treeHeight;
        }
    }
}
