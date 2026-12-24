using Football.Application.Features.Stats.Mappings;
using Football.Application.Features.Stats.Models;
using Football.Application.Interfaces;
using Football.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Football.Application.Features.Stats;

public record GetGameStatsQuery : IRequest<GameStatDto>
{
    public int Id { get; init; }
}

public class GetGameStatsQueryHandler : IRequestHandler<GetGameStatsQuery, GameStatDto?>
{
    private readonly IFootballDbContext _footballDbContext;

    public GetGameStatsQueryHandler(IFootballDbContext footballDbContext)
    {
        _footballDbContext = footballDbContext;
    }

    public async Task<GameStatDto?> Handle(GetGameStatsQuery request, CancellationToken cancellationToken)
    {
        Game? game = await _footballDbContext.Games
                .Where(game => game.Id == request.Id)
                .SingleOrDefaultAsync(cancellationToken: cancellationToken);

        if (game is null) return default;

        List<StatDto> gameStats = await _footballDbContext.Stats.Where(s => s.GameId == request.Id)
            .Select(StatMappings.ToStatDto)
            .ToListAsync(cancellationToken);

        return new GameStatDto()
        {
            GameId = request.Id,
            Stats = gameStats
        };
    }
}
