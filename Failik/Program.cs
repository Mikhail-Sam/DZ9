using Failik.CompetitionManagers;
using Failik.Game;
using Failik.Teams;
using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var russiaTeam = new Team("Россия");
            var franceTeam = new Team("Франция");
            var chinaTeam = new Team("Китай");
            var kazakhstanTeam = new Team("Казахстан");

            var teams = new List<Team>()
            {
                russiaTeam,
                franceTeam,
                chinaTeam,
                kazakhstanTeam
            };


            var competitionManager = new CompetitionManager(teams);

            competitionManager.AddGame(new BeachGame());
            competitionManager.AddGame(new MouseTrapGame());

            competitionManager.RunCompetition();
        }
    }
}