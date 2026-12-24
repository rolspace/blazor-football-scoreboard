using Football.Application.Features.Plays.Models;
using Football.Application.Features.Stats;
using Football.Application.Features.Stats.Mappings;
using Football.Application.Features.Stats.Models;
using Football.Domain.Entities;

namespace Football.Application.UnitTests;

public class StatMappingsTest
{
    [Fact]
    public void StatMappings_StatsForHomeTeam_MapsToStatDto()
    {
        // Arrange
        var game = new Game
        {
            Id = 1,
            HomeTeam = "Chiefs",
            AwayTeam = "Bills"
        };

        var stat = new Stat
        {
            GameId = 1,
            Game = game,
            Team = "Chiefs",
            Score = 21,
            PassingYards = 350,
            Sacks = 2,
            Punts = 3,
            ReturnYards = 75
        };

        IQueryable<Stat> stats = new List<Stat> { stat }.AsQueryable();

        // Act
        StatDto result = stats.Select(StatMappings.ToStatDto).First();

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Chiefs", result.Team);
        Assert.Equal(21, result.Score);
        Assert.True(result.Home);
        Assert.Equal(350, result.PassingYards);
        Assert.Equal(2, result.Sacks);
        Assert.Equal(3, result.Punts);
        Assert.Equal(75, result.ReturnYards);
    }

    [Fact]
    public void StatMappings_StatsForVisitingTeam_MapsToStatDto()
    {
        // Arrange
        var game = new Game
        {
            Id = 1,
            HomeTeam = "Chiefs",
            AwayTeam = "Bills"
        };

        var stat = new Stat
        {
            GameId = 1,
            Game = game,
            Team = "Bills",
            Score = 14,
            PassingYards = 280,
            Sacks = 1,
            Punts = 5,
            ReturnYards = 50
        };

        IQueryable<Stat> stats = new List<Stat> { stat }.AsQueryable();

        // Act
        StatDto result = stats.Select(StatMappings.ToStatDto).First();

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Bills", result.Team);
        Assert.Equal(14, result.Score);
        Assert.False(result.Home);
        Assert.Equal(280, result.PassingYards);
        Assert.Equal(1, result.Sacks);
        Assert.Equal(5, result.Punts);
        Assert.Equal(50, result.ReturnYards);
    }

    [Fact]
    public void StatMappings_Stat_MapsToStatDto()
    {
        // Arrange
        var stat = new Stat
        {
            GameId = 1,
            Game = null,
            Team = "Chiefs",
            Score = 21,
            PassingYards = 350,
            Sacks = 2,
            Punts = 3,
            ReturnYards = 75
        };

        IQueryable<Stat> stats = new List<Stat> { stat }.AsQueryable();

        // Act
        StatDto result = stats.Select(StatMappings.ToStatDto).First();

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Chiefs", result.Team);
        Assert.Equal(21, result.Score);
        Assert.False(result.Home); // Should be false when Game is null
        Assert.Equal(350, result.PassingYards);
        Assert.Equal(2, result.Sacks);
        Assert.Equal(3, result.Punts);
        Assert.Equal(75, result.ReturnYards);
    }

    [Fact]
    public void ToSaveGameStatsCommand_HomeTeamPassPlay_CreditsHomeTeamPassingYards()
    {
        // Arrange
        var playDto = new PlayDto
        {
            GameId = 7,
            HomeTeam = "Chiefs",
            HomeScore = 21,
            AwayTeam = "Bills",
            AwayScore = 14,
            Quarter = 3,
            QuarterSecondsRemaining = 540,
            PlayType = "pass",
            YardsGained = 15,
            Sack = false,
            HomeTeamPossession = true,
            HomeTeamOnOffense = true,
            AwayTeamOnOffense = false
        };

        // Act
        SaveGameStatsCommand result = playDto.ToSaveGameStatsCommand();

        // Assert
        Assert.Equal(7, result.GameId);
        Assert.Equal(3, result.Quarter);
        Assert.Equal(540, result.QuarterSecondsRemaining);
        Assert.False(result.GameOver);
        Assert.Collection(result.SaveGameStatCommandItems,
            home =>
            {
                Assert.Equal("Chiefs", home.Team);
                Assert.Equal(21, home.Score);
                Assert.Equal(15, home.PassingYards);
                Assert.Equal(0, home.Sacks);
            },
            away =>
            {
                Assert.Equal("Bills", away.Team);
                Assert.Equal(14, away.Score);
                Assert.Equal(0, away.PassingYards);
            });
    }

    [Fact]
    public void ToSaveGameStatsCommand_AwayTeamKickoffReturn_CreditsAwayTeamReturnYards()
    {
        // Arrange
        var playDto = new PlayDto
        {
            GameId = 7,
            HomeTeam = "Chiefs",
            AwayTeam = "Bills",
            PlayType = "kickoff",
            Kickoff = true,
            ReturnYards = 30,
            HomeTeamPossession = false,
            GameOver = true
        };

        // Act
        SaveGameStatsCommand result = playDto.ToSaveGameStatsCommand();

        // Assert
        Assert.True(result.GameOver);
        Assert.Equal(0, result.SaveGameStatCommandItems[0].ReturnYards);
        Assert.Equal(30, result.SaveGameStatCommandItems[1].ReturnYards);
    }
}
