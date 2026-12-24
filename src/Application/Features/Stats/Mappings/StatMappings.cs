using System.Linq.Expressions;
using Football.Application.Features.Plays.Models;
using Football.Application.Features.Stats.Models;
using Football.Domain.Entities;

namespace Football.Application.Features.Stats.Mappings;

public static class StatMappings
{
    // Expression (not a delegate) so EF Core translates the projection to SQL.
    public static readonly Expression<Func<Stat, StatDto>> ToStatDto = s => new StatDto
    {
        Team = s.Team,
        Score = s.Score,
        Home = s.Game != null && s.Game.HomeTeam == s.Team,
        PassingYards = s.PassingYards,
        Sacks = s.Sacks,
        Punts = s.Punts,
        ReturnYards = s.ReturnYards
    };

    public static SaveGameStatsCommand ToSaveGameStatsCommand(this PlayDto s) => new()
    {
        GameId = s.GameId,
        Quarter = s.Quarter,
        QuarterSecondsRemaining = s.QuarterSecondsRemaining,
        GameOver = s.GameOver,
        SaveGameStatCommandItems =
        [
            new()
            {
                Team = s.HomeTeam,
                Score = s.HomeScore,
                PassingYards = s.HomeTeamOnOffense && s.PlayType == "pass" ? s.YardsGained : 0,
                Sacks = s.AwayTeamOnOffense && Convert.ToBoolean(s.Sack) ? 1 : 0,
                Punts = s.Punt && s.HomeTeamPossession && Convert.ToBoolean(s.PuntAttempt) ? 1 : 0,
                ReturnYards = s.Kickoff && s.HomeTeamPossession && s.ReturnYards != null ? (int)s.ReturnYards : 0
            },
            new()
            {
                Team = s.AwayTeam,
                Score = s.AwayScore,
                PassingYards = s.AwayTeamOnOffense && s.PlayType == "pass" ? s.YardsGained : 0,
                Sacks = s.HomeTeamOnOffense && Convert.ToBoolean(s.Sack) ? 1 : 0,
                Punts = s.Punt && !s.HomeTeamPossession && Convert.ToBoolean(s.PuntAttempt) ? 1 : 0,
                ReturnYards = s.Kickoff && !s.HomeTeamPossession && s.ReturnYards != null ? (int)s.ReturnYards : 0
            }
        ]
    };
}
