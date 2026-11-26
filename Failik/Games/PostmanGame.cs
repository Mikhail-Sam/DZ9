using Failik.Interfaces;

namespace Failik.Game
{
    public class PostmanGame : IGame
    {
        public string Play(string teamName)
        {
            Console.WriteLine($"{teamName}: Игра Почтальоны началась");
            Random random = new Random();
            int result = random.Next(1, 101);

            if (result > 50)
                return $"{teamName} выиграла игру Почтальоны";
            else
                return $"{teamName} проиграла игру Почтальоны";
        }
    }
}