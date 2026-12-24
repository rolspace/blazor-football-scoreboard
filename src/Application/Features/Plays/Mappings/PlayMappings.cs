using System.Linq.Expressions;
using Football.Application.Features.Plays.Models;
using Football.Domain.Entities;

namespace Football.Application.Features.Plays.Mappings;

public static class PlayMappings
{
    // Expression (not a delegate) so EF Core translates the projection to SQL.
    // TODO: (PlayType != "kickoff" || PlayType != "punt") is always true; kept as-is to preserve behavior.
    public static readonly Expression<Func<Play, PlayDto>> ToPlayDto = p => new PlayDto
    {
        Id = p.PlayId,
        GameId = p.GameId,
        HomeTeam = p.HomeTeam,
        HomeScore = p.HomeScore,
        AwayTeam = p.AwayTeam,
        AwayScore = p.AwayScore,
        Quarter = p.Quarter,
        QuarterSecondsRemaining = p.QuarterSecondsRemaining ?? 0,
        GameOver = p.Description == "END GAME",
        Description = p.Description,
        PlayType = p.PlayType,
        YardsGained = p.YardsGained,
        Sack = p.Sack,
        Kickoff = p.PlayType == "kickoff",
        PuntAttempt = p.PuntAttempt,
        Punt = p.PlayType == "punt",
        ReturnYards = p.ReturnYards,
        HomeTeamPossession = p.Posteam == p.HomeTeam,
        HomeTeamOnOffense = p.Posteam == p.HomeTeam && (p.PlayType != "kickoff" || p.PlayType != "punt"),
        AwayTeamOnOffense = p.Posteam == p.AwayTeam && (p.PlayType != "kickoff" || p.PlayType != "punt")
    };
}
