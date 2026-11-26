using Failik.Interfaces;

namespace Failik.Teams
{
    public class Team //// Класс команды
    {
        private readonly string _name;

        public Team(string name)
        {
            _name = name;
        }

        public string Name => _name;

        public string ParticipateInGame(IGame game)
        {
            return game.Play(_name);
        }
    }
}