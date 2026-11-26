using Failik.Interfaces;

namespace Failik.Game
{
    public class MouseTrapGame : IGame
    {
        public string Play(string teamName)
        {
            Console.WriteLine($"{teamName}: Игра Мышеловка началась");
            Random random = new Random();
            int result = random.Next(1, 101);

            if (result > 50)
                return $"{teamName} выиграла игру Мышеловка";
            else
                return $"{teamName} проиграла игру Мышеловка";
        }
    }
}