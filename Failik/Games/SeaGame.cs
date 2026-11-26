using Failik.Interfaces;

namespace Failik.Game
{
    public class SeaGame : IGame
    {
        public string Play(string teamName)
        {
            Console.WriteLine($"{teamName}: Игра Море началась");
            Random random = new Random();
            int result = random.Next(1, 101);

            if (result > 50)
                return $"{teamName} выиграла игру Море";
            else
                return $"{teamName} проиграла игру Море";
        }
    }
}