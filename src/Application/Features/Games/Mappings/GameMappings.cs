using System.Linq.Expressions;
using Football.Application.Features.Games.Models;
using Football.Domain.Entities;

namespace Football.Application.Features.Games.Mappings;

public static class GameMappings
{
    // Expression (not a delegate) so EF Core translates the projection to SQL.
    public static readonly Expression<Func<Game, GameDto>> ToGameDto = g => new GameDto
    {
        Id = g.Id,
        Week = g.Week,
        HomeTeam = g.HomeTeam,
        HomeScore = g.Stats.Where(s => s.Team == g.HomeTeam).Select(s => s.Score).SingleOrDefault(),
        AwayTeam = g.AwayTeam,
        AwayScore = g.Stats.Where(s => s.Team == g.AwayTeam).Select(s => s.Score).SingleOrDefault(),
        State = g.State.HasValue ? g.State.Value.ToString() : string.Empty,
        Quarter = g.Quarter ?? 1,
        QuarterSecondsRemaining = g.QuarterSecondsRemaining ?? 900
    };
}
