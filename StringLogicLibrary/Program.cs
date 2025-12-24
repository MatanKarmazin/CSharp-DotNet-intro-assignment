using System;

namespace Ex01_04
{
    class Program
    {
        public static void Main()
        {
            string userInput = GetInputFromUser.GettingAndValidatingInput();
            StringStatictics.PrintStringStatistics(userInput);
        }
    }
}