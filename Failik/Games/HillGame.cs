using Failik.Interfaces;

namespace Failik.Game
{
    public class HillGame : IGame
    {
        public string Play(string teamName)
        {
            Console.WriteLine($"{teamName}: Игра Горка началась");
            Random random = new Random();
            int result = random.Next(1, 101);

            if (result > 50)
                return $"{teamName} выиграла игру Горка";
            else
                return $"{teamName} проиграла игру Горка";
        }
    }
}