using Failik.Interfaces;
using Failik.Teams;

namespace Failik.CompetitionManagers
{
    public class CompetitionManager
    {
        private List<Team> _teams;
        private List<IGame> _games;

        public CompetitionManager(List<Team> teams)
        {
            _teams = teams;
            _games = new List<IGame>();
        }

        public void AddGame(IGame game)
        {
            _games.Add(game);
        }

        public void RunCompetition()
        {
            foreach (var game in _games) //перебирает все зарегистрированные игры 
            {
                foreach (var team in _teams) //проходит по каждой команде
                {
                    var result = team.ParticipateInGame(game); //возвращает строку с результатом выступления команды в конкретной игре
                    Console.WriteLine(result);
                }
            }
        }
    }
}