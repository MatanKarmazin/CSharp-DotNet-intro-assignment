namespace Ex01_05
{
    class Program
    {
        static void Main()
        {
            string userInput = GetInputFromUser.GetNumberFromUser();
            NumberStatistics.BiggerThanFirstNumber(userInput);
            NumberStatistics.DivisibleByThree(userInput);
            NumberStatistics.DifferenceBetweenBiggestAndSmallest(userInput);
            NumberStatistics.MostFrequentNumber(userInput);
        }
    }
}