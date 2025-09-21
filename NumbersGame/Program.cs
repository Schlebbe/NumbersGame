namespace NumbersGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                var difficulty = SelectDifficulty();
                var guesses = 8 - difficulty;
                var maxNumber = difficulty * 10;
                var random = new Random();
                var number = random.Next(1, maxNumber + 1);

                Console.WriteLine($"Du har valt svårighetsgrad {difficulty}. Du får {guesses} försök att gissa rätt nummer.");
                Console.WriteLine($"Välkommen! Jag tänker på ett nummer mellan 1 och {maxNumber}. Kan du gissa vilket? Du får {guesses} försök.");

                for (int i = 0; i < guesses; i++)
                {
                    var userInput = Console.ReadLine();

                    if (int.TryParse(userInput, out int guessedNumber))
                    {
                        var correctGuess = CheckGuess(number, guessedNumber, random);
                        if (correctGuess)
                        {
                            break;
                        }
                        else
                        {
                            if (i == guesses - 1)
                            {
                                Console.WriteLine($"Tyvärr, du lyckades inte gissa talet på {guesses} försök!");
                            }
                        }
                    }
                }

                var playAgain = PlayAgain();

                if (!playAgain)
                {
                    Console.WriteLine("Tack för att du spelade!");
                    break;
                }

                Console.Clear();
            }
        }

        private static bool PlayAgain()
        {
            Console.WriteLine("Vill du spela igen? (y/n):");
            var playAgain = Console.ReadLine();
            if (playAgain?.ToLower() == "y")
            {
                return true;
            }
            else if (playAgain?.ToLower() == "n")
            {
                return false;
            }
            Console.WriteLine("Ogiltigt val. Försök igen.");
            return PlayAgain();
        }

        private static int SelectDifficulty()
        {
            Console.WriteLine("Välj svårighetsgrad mellan 1-5:");
            var userInput = Console.ReadLine();
            if (int.TryParse(userInput, out int difficulty))
            {
                if (difficulty >= 1 && difficulty <= 5)
                {
                    return difficulty;
                }
            }
            Console.WriteLine("Ogiltigt val. Försök igen.");
            return SelectDifficulty();
        }

        private static bool CheckGuess(int number, int guessedNumber, Random rnd)
        {
            if (guessedNumber == number)
            {
                Console.WriteLine(Responses.Correct[rnd.Next(0, Responses.Correct.Length)]);
                return true;
            }
            else if (guessedNumber < number)
            {
                Console.WriteLine(CompareNumber(number, guessedNumber, rnd) + Responses.TooLow[rnd.Next(0, Responses.TooLow.Length)]);
            }
            else if (guessedNumber > number)
            {
                Console.WriteLine(CompareNumber(number, guessedNumber, rnd) + Responses.TooHigh[rnd.Next(0, Responses.TooHigh.Length)]);
            }

            return false;
        }

        private static string CompareNumber(int number, int guessedNumber, Random rnd)
        {
            if (Math.Abs(number - guessedNumber) <= 5)
            {
                return Responses.Close[rnd.Next(0, Responses.Close.Length)] + " ";
            }
            else if (Math.Abs(number - guessedNumber) >= 10)
            {
                return Responses.Far[rnd.Next(0, Responses.Close.Length)] + " ";
            }
            else
            {
                return string.Empty;
            }
        }
    }
}
