using Failik.Interfaces;

namespace Failik.Game
{
    public class FishingGame : IGame
    {
        public string Play(string teamName)
        {
            Console.WriteLine($"{teamName}: Игра Рыбалка началась");
            Random random = new Random();
            int result = random.Next(1, 101);

            if (result > 50)
                return $"{teamName} выиграла игру Рыбалка";
            else
                return $"{teamName} проиграла игру Рыбалка";
        }
    }
}