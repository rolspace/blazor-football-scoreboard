using Football.Application.Features.Plays.Mappings;
using Football.Application.Features.Plays.Models;
using Football.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Football.Application.Features.Plays;

public record GetPlaysQuery : IRequest<IEnumerable<PlayDto>>
{
    public int Week { get; set; }

    public int Quarter { get; set; }

    public int QuarterSecondsRemaining { get; set; }
}

public class GetPlaysQueryHandler : IRequestHandler<GetPlaysQuery, IEnumerable<PlayDto>>
{
    private readonly IFootballDbContext _footballDbContext;

    public GetPlaysQueryHandler(IFootballDbContext footballDbContext)
    {
        _footballDbContext = footballDbContext;
    }

    public async Task<IEnumerable<PlayDto>> Handle(GetPlaysQuery request, CancellationToken cancellationToken)
    {
        return await _footballDbContext.Plays
            .Where(p => p.Week == request.Week
                && p.Quarter == request.Quarter
                && p.QuarterSecondsRemaining.HasValue
                && p.QuarterSecondsRemaining == request.QuarterSecondsRemaining)
            .Select(PlayMappings.ToPlayDto)
            .ToListAsync(cancellationToken: cancellationToken);
    }
}
