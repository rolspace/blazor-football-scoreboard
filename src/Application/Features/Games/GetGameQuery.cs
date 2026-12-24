using Football.Application.Features.Games.Mappings;
using Football.Application.Features.Games.Models;
using Football.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Football.Application.Features.Games;

public record GetGameQuery : IRequest<GameDto>
{
    public int Id { get; init; }
}

public class GetGameQueryHandler : IRequestHandler<GetGameQuery, GameDto?>
{
    private readonly IFootballDbContext _footballDbContext;

    public GetGameQueryHandler(IFootballDbContext footballDbContext)
    {
        _footballDbContext = footballDbContext;
    }

    public async Task<GameDto?> Handle(GetGameQuery request, CancellationToken cancellationToken)
    {
        return await _footballDbContext.Games
                .Where(game => game.Id == request.Id)
                .Select(GameMappings.ToGameDto)
                .SingleOrDefaultAsync(cancellationToken: cancellationToken);
    }
}
