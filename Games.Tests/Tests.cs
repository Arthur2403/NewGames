using Microsoft.EntityFrameworkCore;
using Xunit;
using Games.Data;
using Games.Models;
using System.Linq;
using Games.Data;
using Games.Models;

public class GamesTests
{
    private AppDbContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public void AddStudio_ShouldNotAddExistingStudio()
    {
        using var context = GetInMemoryContext();
        var country = new Country { Name = "TestCountry" };
        var city = new City { Name = "TestCity", Country = country };
        context.Countries.Add(country);
        context.Cities.Add(city);
        context.SaveChanges();

        var existingStudio = new Studio { Name = "TestStudio", CityId = city.Id };
        context.Studios.Add(existingStudio);
        context.SaveChanges();

        bool exists = context.Studios.Any(s => s.Name == "TestStudio");
        Assert.True(exists);

        var duplicateStudio = new Studio { Name = "TestStudio", CityId = city.Id };
        if (!context.Studios.Any(s => s.Name == duplicateStudio.Name))
        {
            context.Studios.Add(duplicateStudio);
            context.SaveChanges();
        }

        var count = context.Studios.Count(s => s.Name == "TestStudio");
        Assert.Equal(1, count);
    }

    [Fact]
    public void Top3StudiosByGamesCount_ShouldReturnTop3()
    {
        using var context = GetInMemoryContext();
        var country = new Country { Name = "TestCountry" };
        var city = new City { Name = "TestCity", Country = country };
        context.Countries.Add(country);
        context.Cities.Add(city);
        context.SaveChanges();

        var studio1 = new Studio { Name = "Studio1", CityId = city.Id };
        var studio2 = new Studio { Name = "Studio2", CityId = city.Id };
        var studio3 = new Studio { Name = "Studio3", CityId = city.Id };
        var studio4 = new Studio { Name = "Studio4", CityId = city.Id };
        context.Studios.AddRange(studio1, studio2, studio3, studio4);
        context.SaveChanges();

        context.Games.AddRange(
            new Game { Name = "Game1", StudioId = studio1.Id },
            new Game { Name = "Game2", StudioId = studio1.Id },
            new Game { Name = "Game3", StudioId = studio1.Id },
            new Game { Name = "Game4", StudioId = studio2.Id },
            new Game { Name = "Game5", StudioId = studio2.Id },
            new Game { Name = "Game6", StudioId = studio3.Id }
        );
        context.SaveChanges();

        var top3 = context.Studios
            .Select(s => new { StudioName = s.Name, GameCount = s.Games.Count() })
            .OrderByDescending(x => x.GameCount)
            .Take(3)
            .ToList();

        Assert.Equal(3, top3.Count);
        Assert.Equal("Studio1", top3[0].StudioName);
        Assert.Equal(3, top3[0].GameCount);
        Assert.Equal("Studio2", top3[1].StudioName);
        Assert.Equal(2, top3[1].GameCount);
        Assert.Equal("Studio3", top3[2].StudioName);
        Assert.Equal(1, top3[2].GameCount);
    }

    [Fact]
    public void DeleteGamesWithZeroSales_ShouldRemoveGamesWithZeroDownloads()
    {
        using var context = GetInMemoryContext();
        var country = new Country { Name = "TestCountry" };
        var city = new City { Name = "TestCity", Country = country };
        var studio = new Studio { Name = "TestStudio", City = city };
        context.Countries.Add(country);
        context.Cities.Add(city);
        context.Studios.Add(studio);
        context.SaveChanges();

        context.Games.AddRange(
            new Game { Name = "Game1", DownloadsCount = 0, StudioId = studio.Id },
            new Game { Name = "Game2", DownloadsCount = 100, StudioId = studio.Id },
            new Game { Name = "Game3", DownloadsCount = 0, StudioId = studio.Id }
        );
        context.SaveChanges();

        var zeroSalesGames = context.Games.Where(g => g.DownloadsCount == 0).ToList();
        context.Games.RemoveRange(zeroSalesGames);
        context.SaveChanges();

        var remainingGames = context.Games.Count();
        Assert.Equal(1, remainingGames);
        var remainingGame = context.Games.First();
        Assert.Equal("Game2", remainingGame.Name);
        Assert.Equal(100, remainingGame.DownloadsCount);
    }
}