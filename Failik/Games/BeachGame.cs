using Failik.Interfaces;

namespace Failik.Game
{
    public class BeachGame: IGame
    {

        public string Play(string teamName)
        {
            Console.WriteLine($"{teamName}: Игра Пляж началась");
            Random random = new Random();
            int result = random.Next(1, 101); // Случайное число от 1 до 100

            if (result > 50)
                return $"{teamName} выиграла игру 'Пляж'";
            else
                return $"{teamName} проиграла игру 'Пляж'";
        }
    }
}