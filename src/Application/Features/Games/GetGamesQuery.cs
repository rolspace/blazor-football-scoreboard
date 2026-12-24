using Football.Application.Features.Games.Mappings;
using Football.Application.Features.Games.Models;
using Football.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Football.Application.Features.Games;

public record GetGamesQuery : IRequest<IEnumerable<GameDto>>
{
    public int Week { get; init; }
}

public class GetGamesQueryHandler : IRequestHandler<GetGamesQuery, IEnumerable<GameDto>>
{
    private readonly IFootballDbContext _footballDbContext;

    public GetGamesQueryHandler(IFootballDbContext footballDbContext)
    {
        _footballDbContext = footballDbContext;
    }

    public async Task<IEnumerable<GameDto>> Handle(GetGamesQuery request, CancellationToken cancellationToken)
    {
        return await _footballDbContext.Games
                .Where(game => game.Week == request.Week)
                .Select(GameMappings.ToGameDto)
                .ToListAsync(cancellationToken: cancellationToken);
    }
}
