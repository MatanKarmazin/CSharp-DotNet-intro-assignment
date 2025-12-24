using System;

namespace Ex01_02
{
    public class StaticPrintTree
    {
        public static void PrintNumberTree(int treeHeight)
        {
            int currentDigit = 1;
            char currentLetter = 'A';
            int maxNumbersInLine = 2 * (treeHeight - 3) + 1;
            int maxLineLength = (maxNumbersInLine * 2) - 1;

            for (int i = 0; i < treeHeight - 2; i++)
            {
                Console.Write(currentLetter + " ");
                currentLetter++;
                int numbersInLine = 2 * i + 1;
                int lineLength = (numbersInLine * 2) - 1;
                int spacesBefore = (maxLineLength - lineLength) / 2;

                for (int space = 0; space < spacesBefore; space++)
                {
                    Console.Write(' ');
                }

                for (int j = 0; j < numbersInLine; j++)
                {
                    Console.Write(currentDigit + " ");
                    currentDigit++;
                    if (currentDigit > 9)
                    {
                        currentDigit = 1;

                    }
                }

                Console.WriteLine("");
            }

            int rootLength = 3;
            int rootSpacesBefore = (maxLineLength - rootLength) / 2;

            for (int i = 0; i < 2; i++)
            {
                Console.Write(currentLetter);
                currentLetter++;
                Console.Write(" ");

                for (int space = 0; space < rootSpacesBefore; space++)
                {
                    Console.Write(' ');
                }

                Console.Write("|" + currentDigit + "|");
                Console.WriteLine("");
            }
        }
    }
}