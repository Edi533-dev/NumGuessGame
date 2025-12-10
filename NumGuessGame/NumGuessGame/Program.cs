namespace NumGuessGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            static void gamerun()
                {
                int numberToGuess;
                int userGuess = 0;
                int numberOfGuesses = 0;

                Console.WriteLine("Willkommen Zum Spiel!\n");

                Console.WriteLine("Gebe deine Geheimzahl ein!");
                numberToGuess = Convert.ToInt32(Console.ReadLine());
                Console.Clear();

                Console.WriteLine("Errate die Geheimzahl!");
                while (numberToGuess != userGuess)
                { 
                    userGuess = Convert.ToInt32(Console.ReadLine());
                    numberOfGuesses++;

                    if (userGuess < numberToGuess)
                    {
                        Console.WriteLine("Zu Niedrig! Versuche es erneut.");
                    }
                    else if (userGuess > numberToGuess)
                    {
                        Console.WriteLine("Zu Hoch! Versuche es erneut");
                    }
                    else
                    {
                        Console.WriteLine("Richtige Zahl! Du hast " + numberOfGuesses + " Versuche gebraucht!");
                    }
                }
            }            
            
            
            gamerun();



        }
    }
}
