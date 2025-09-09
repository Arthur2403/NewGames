using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Games.Data;
using Games.Models;
using System;
using System.Linq;
using Games.Data;
using Games.Models;

class Program
{
    static void Main(string[] args)
    {
        var services = new ServiceCollection();
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=GamesDb;Trusted_Connection=True;MultipleActiveResultSets=true"));

        var serviceProvider = services.BuildServiceProvider();
        using var context = serviceProvider.GetRequiredService<AppDbContext>();

        context.Database.EnsureCreated();

        if (!context.Countries.Any())
        {
            var ukraine = new Country { Name = "Україна" };
            var kyiv = new City { Name = "Київ", Country = ukraine };
            var gsc = new Studio { Name = "GSC Game World", City = kyiv };
            var stalker = new Game { Name = "S.T.A.L.K.E.R. 2", Genre = "Шутер", DownloadsCount = 1000000, Type = GameType.SinglePlayer, Studio = gsc };
            var csgo = new Game { Name = "Counter-Strike 2", Genre = "Шутер", DownloadsCount = 5000000, Type = GameType.MultiPlayer, Studio = gsc };

            context.Countries.Add(ukraine);
            context.Cities.Add(kyiv);
            context.Studios.Add(gsc);
            context.Games.Add(stalker);
            context.Games.Add(csgo);
            context.SaveChanges();
        }

        while (true)
        {
            Console.WriteLine("\nМеню:");
            Console.WriteLine("1. Кількість однокористувацьких ігор");
            Console.WriteLine("2. Кількість багатокористувацьких ігор");
            Console.WriteLine("3. Гра з максимальною кількістю продажів певного стилю");
            Console.WriteLine("4. Топ-5 ігор за найбільшою кількістю продажів певного стилю");
            Console.WriteLine("15. Топ-5 ігор за найменшою кількістю продажів певного стилю");
            Console.WriteLine("6. Повна інформація про гру");
            Console.WriteLine("7. Студії та переважний стиль ігор");
            Console.WriteLine("8. Додати студію");
            Console.WriteLine("9. Змінити дані студії");
            Console.WriteLine("10. Видалити студію");
            Console.WriteLine("11. Додати гру");
            Console.WriteLine("12. Змінити дані гри");
            Console.WriteLine("13. Видалити гру");
            Console.WriteLine("14. Вихід");
            Console.WriteLine("15. Топ-3 студії з максимальною кількістю ігор");
            Console.WriteLine("16. Студія з максимальною кількістю ігор");
            Console.WriteLine("17. Топ-3 найпопулярніші стилі за кількістю ігор");
            Console.WriteLine("18. Найпопулярніший стиль за кількістю ігор");
            Console.WriteLine("19. Топ-3 найпопулярніші стилі за кількістю продажів");
            Console.WriteLine("20. Найпопулярніший стиль за кількістю продажів");
            Console.WriteLine("21. Топ-3 найпопулярніші однокористувацькі гри за кількістю продажів");
            Console.WriteLine("22. Топ-3 найпопулярніші багатокористувацькі гри за кількістю продажів");
            Console.WriteLine("23. Найпопулярніша однокористувацька гра за кількістю продажів");
            Console.WriteLine("24. Найпопулярніша багатокористувацька гра за кількістю продажів");
            Console.WriteLine("25. Найпопулярніша гра за кількістю продажів");
            Console.WriteLine("26. Видалити ігри з нульовою кількістю продажів");
            Console.WriteLine("27. Видалити ігри з певною кількістю продажів");

            Console.Write("Виберіть опцію: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    int singleCount = context.Games.Count(g => g.Type == GameType.SinglePlayer);
                    Console.WriteLine($"Кількість однокористувацьких ігор: {singleCount}");
                    break;
                case "2":
                    int multiCount = context.Games.Count(g => g.Type == GameType.MultiPlayer);
                    Console.WriteLine($"Кількість багатокористувацьких ігор: {multiCount}");
                    break;
                case "3":
                    Console.Write("Введіть стиль (жанр): ");
                    string genreMax = Console.ReadLine() ?? string.Empty;
                    var maxGame = context.Games
                        .Where(g => g.Genre == genreMax)
                        .OrderByDescending(g => g.DownloadsCount)
                        .FirstOrDefault();
                    if (maxGame != null)
                        Console.WriteLine($"Гра з max продажами в стилі {genreMax}: {maxGame.Name} ({maxGame.DownloadsCount})");
                    else
                        Console.WriteLine("Немає ігор у цьому стилі.");
                    break;
                case "4":
                    Console.Write("Введіть стиль (жанр): ");
                    string genreTop5Max = Console.ReadLine() ?? string.Empty;
                    var top5Max = context.Games
                        .Where(g => g.Genre == genreTop5Max)
                        .OrderByDescending(g => g.DownloadsCount)
                        .Take(5)
                        .ToList();
                    Console.WriteLine("Топ-5 за max продажами:");
                    foreach (var g in top5Max) Console.WriteLine($"{g.Name} - {g.DownloadsCount}");
                    break;
                case "15":
                    Console.Write("Введіть стиль (жанр): ");
                    string genreTop5Min = Console.ReadLine() ?? string.Empty;
                    var top5Min = context.Games
                        .Where(g => g.Genre == genreTop5Min)
                        .OrderBy(g => g.DownloadsCount)
                        .Take(5)
                        .ToList();
                    Console.WriteLine("Топ-5 за min продажами:");
                    foreach (var g in top5Min) Console.WriteLine($"{g.Name} - {g.DownloadsCount}");
                    break;
                case "6":
                    Console.Write("Введіть ID гри: ");
                    if (int.TryParse(Console.ReadLine(), out int gameId))
                    {
                        var gameInfo = context.Games
                            .Include(g => g.Studio)
                                .ThenInclude(s => s.City)
                                    .ThenInclude(c => c.Country)
                            .FirstOrDefault(g => g.Id == gameId);
                        if (gameInfo != null)
                            Console.WriteLine($"Гра: {gameInfo.Name}, Жанр: {gameInfo.Genre}, Продажі: {gameInfo.DownloadsCount}, Тип: {gameInfo.Type}, Студія: {gameInfo.Studio?.Name}, Місто: {gameInfo.Studio?.City?.Name}, Країна: {gameInfo.Studio?.City?.Country?.Name}");
                        else
                            Console.WriteLine("Гра не знайдена.");
                    }
                    break;
                case "7":
                    var studiosGenres = context.Studios
                        .Select(s => new
                        {
                            StudioName = s.Name,
                            DominantGenre = s.Games
                                .GroupBy(g => g.Genre)
                                .OrderByDescending(grp => grp.Count())
                                .Select(grp => grp.Key)
                                .FirstOrDefault()
                        })
                        .ToList();
                    Console.WriteLine("Студії та переважний стиль:");
                    foreach (var sg in studiosGenres) Console.WriteLine($"{sg.StudioName} - {sg.DominantGenre ?? "Немає ігор"}");
                    break;
                case "8":
                    Console.Write("Назва нової студії: ");
                    string newStudioName = Console.ReadLine() ?? string.Empty;
                    if (context.Studios.Any(s => s.Name == newStudioName))
                    {
                        Console.WriteLine("Студія вже існує.");
                    }
                    else
                    {
                        Console.Write("ID міста: ");
                        if (int.TryParse(Console.ReadLine(), out int cityIdAdd))
                        {
                            var city = context.Cities.Find(cityIdAdd);
                            if (city != null)
                            {
                                var newStudio = new Studio { Name = newStudioName, CityId = cityIdAdd };
                                context.Studios.Add(newStudio);
                                context.SaveChanges();
                                Console.WriteLine("Студію додано.");
                            }
                            else
                            {
                                Console.WriteLine("Місто не знайдено.");
                            }
                        }
                    }
                    break;
                case "9":
                    Console.Write("ID студії для зміни: ");
                    if (int.TryParse(Console.ReadLine(), out int studioIdUpdate))
                    {
                        var studioUpdate = context.Studios.Find(studioIdUpdate);
                        if (studioUpdate != null)
                        {
                            Console.Write("Нова назва (порожньо, щоб не змінювати): ");
                            string newName = Console.ReadLine() ?? string.Empty;
                            if (!string.IsNullOrEmpty(newName)) studioUpdate.Name = newName;

                            Console.Write("Нове ID міста (порожньо, щоб не змінювати): ");
                            string newCityIdStr = Console.ReadLine() ?? string.Empty;
                            if (int.TryParse(newCityIdStr, out int newCityId)) studioUpdate.CityId = newCityId;

                            context.SaveChanges();
                            Console.WriteLine("Дані змінено.");
                        }
                        else
                        {
                            Console.WriteLine("Студія не знайдена.");
                        }
                    }
                    break;
                case "10":
                    Console.Write("Назва студії для видалення: ");
                    string studioNameDelete = Console.ReadLine() ?? string.Empty;
                    var studioDelete = context.Studios.FirstOrDefault(s => s.Name == studioNameDelete);
                    if (studioDelete != null)
                    {
                        Console.Write("Підтвердіть видалення (так/ні): ");
                        if (Console.ReadLine()?.ToLower() == "так")
                        {
                            context.Studios.Remove(studioDelete);
                            context.SaveChanges();
                            Console.WriteLine("Студію видалено.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Студія не знайдена.");
                    }
                    break;
                case "11":
                    Console.Write("Назва нової гри: ");
                    string newGameName = Console.ReadLine() ?? string.Empty;
                    Console.Write("Жанр: ");
                    string newGenre = Console.ReadLine() ?? string.Empty;
                    Console.Write("Кількість продажів: ");
                    long.TryParse(Console.ReadLine(), out long newDownloads);
                    Console.Write("Тип (SinglePlayer/MultiPlayer): ");
                    Enum.TryParse(Console.ReadLine(), out GameType newType);
                    Console.Write("ID студії: ");
                    if (int.TryParse(Console.ReadLine(), out int studioIdAdd))
                    {
                        var studio = context.Studios.Find(studioIdAdd);
                        if (studio != null)
                        {
                            var newGame = new Game { Name = newGameName, Genre = newGenre, DownloadsCount = newDownloads, Type = newType, StudioId = studioIdAdd };
                            context.Games.Add(newGame);
                            context.SaveChanges();
                            Console.WriteLine("Гру додано.");
                        }
                        else
                        {
                            Console.WriteLine("Студія не знайдена.");
                        }
                    }
                    break;
                case "12":
                    Console.Write("ID гри для зміни: ");
                    if (int.TryParse(Console.ReadLine(), out int gameIdUpdate))
                    {
                        var gameUpdate = context.Games.Find(gameIdUpdate);
                        if (gameUpdate != null)
                        {
                            Console.Write("Нова назва (порожньо, щоб не змінювати): ");
                            string newGName = Console.ReadLine() ?? string.Empty;
                            if (!string.IsNullOrEmpty(newGName)) gameUpdate.Name = newGName;

                            Console.Write("Новий жанр (порожньо, щоб не змінювати): ");
                            string newGGenre = Console.ReadLine() ?? string.Empty;
                            if (!string.IsNullOrEmpty(newGGenre)) gameUpdate.Genre = newGGenre;

                            Console.Write("Нова кількість продажів (порожньо, щоб не змінювати): ");
                            string newGDlStr = Console.ReadLine() ?? string.Empty;
                            if (long.TryParse(newGDlStr, out long newDl)) gameUpdate.DownloadsCount = newDl;

                            Console.Write("Новий тип (SinglePlayer/MultiPlayer, порожньо, щоб не змінювати): ");
                            string newGTypeStr = Console.ReadLine() ?? string.Empty;
                            if (Enum.TryParse(newGTypeStr, out GameType newGType)) gameUpdate.Type = newGType;

                            Console.Write("Нове ID студії (порожньо, щоб не змінювати): ");
                            string newGStudioIdStr = Console.ReadLine() ?? string.Empty;
                            if (int.TryParse(newGStudioIdStr, out int newGStudioId)) gameUpdate.StudioId = newGStudioId;

                            context.SaveChanges();
                            Console.WriteLine("Дані гри змінено.");
                        }
                        else
                        {
                            Console.WriteLine("Гра не знайдена.");
                        }
                    }
                    break;
                case "13":
                    Console.Write("ID гри для видалення: ");
                    if (int.TryParse(Console.ReadLine(), out int gameIdDelete))
                    {
                        var gameDelete = context.Games.Find(gameIdDelete);
                        if (gameDelete != null)
                        {
                            Console.Write("Підтвердіть видалення (так/ні): ");
                            if (Console.ReadLine()?.ToLower() == "так")
                            {
                                context.Games.Remove(gameDelete);
                                context.SaveChanges();
                                Console.WriteLine("Гру видалено.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Гра не знайдена.");
                        }
                    }
                    break;
                case "14":
                    return;
                case "15":
                    var top3StudiosByGames = context.Studios
                        .Select(s => new { StudioName = s.Name, GameCount = s.Games.Count() })
                        .OrderByDescending(x => x.GameCount)
                        .Take(3)
                        .ToList();
                    Console.WriteLine("Топ-3 студії з максимальною кількістю ігор:");
                    foreach (var s in top3StudiosByGames) Console.WriteLine($"{s.StudioName} - {s.GameCount} ігор");
                    break;
                case "16":
                    var maxStudioByGames = context.Studios
                        .Select(s => new { StudioName = s.Name, GameCount = s.Games.Count() })
                        .OrderByDescending(x => x.GameCount)
                        .FirstOrDefault();
                    if (maxStudioByGames != null)
                        Console.WriteLine($"Студія з максимальною кількістю ігор: {maxStudioByGames.StudioName} - {maxStudioByGames.GameCount} ігор");
                    else
                        Console.WriteLine("Немає студій з іграми.");
                    break;
                case "17":
                    var top3GenresByCount = context.Games
                        .GroupBy(g => g.Genre)
                        .Select(g => new { Genre = g.Key, Count = g.Count() })
                        .OrderByDescending(x => x.Count)
                        .Take(3)
                        .ToList();
                    Console.WriteLine("Топ-3 найпопулярніші стилі за кількістю ігор:");
                    foreach (var g in top3GenresByCount) Console.WriteLine($"{g.Genre} - {g.Count} ігор");
                    break;
                case "18":
                    var topGenreByCount = context.Games
                        .GroupBy(g => g.Genre)
                        .Select(g => new { Genre = g.Key, Count = g.Count() })
                        .OrderByDescending(x => x.Count)
                        .FirstOrDefault();
                    if (topGenreByCount != null)
                        Console.WriteLine($"Найпопулярніший стиль за кількістю ігор: {topGenreByCount.Genre} - {topGenreByCount.Count} ігор");
                    else
                        Console.WriteLine("Немає ігор.");
                    break;
                case "19":
                    var top3GenresBySales = context.Games
                        .GroupBy(g => g.Genre)
                        .Select(g => new { Genre = g.Key, TotalSales = g.Sum(x => x.DownloadsCount) })
                        .OrderByDescending(x => x.TotalSales)
                        .Take(3)
                        .ToList();
                    Console.WriteLine("Топ-3 найпопулярніші стилі за кількістю продажів:");
                    foreach (var g in top3GenresBySales) Console.WriteLine($"{g.Genre} - {g.TotalSales} продажів");
                    break;
                case "20":
                    var topGenreBySales = context.Games
                        .GroupBy(g => g.Genre)
                        .Select(g => new { Genre = g.Key, TotalSales = g.Sum(x => x.DownloadsCount) })
                        .OrderByDescending(x => x.TotalSales)
                        .FirstOrDefault();
                    if (topGenreBySales != null)
                        Console.WriteLine($"Найпопулярніший стиль за кількістю продажів: {topGenreBySales.Genre} - {topGenreBySales.TotalSales} продажів");
                    else
                        Console.WriteLine("Немає ігор.");
                    break;
                case "21":
                    var top3SinglePlayer = context.Games
                        .Where(g => g.Type == GameType.SinglePlayer)
                        .OrderByDescending(g => g.DownloadsCount)
                        .Take(3)
                        .ToList();
                    Console.WriteLine("Топ-3 найпопулярніші однокористувацькі гри:");
                    foreach (var g in top3SinglePlayer) Console.WriteLine($"{g.Name} - {g.DownloadsCount} продажів");
                    break;
                case "22":
                    var top3MultiPlayer = context.Games
                        .Where(g => g.Type == GameType.MultiPlayer)
                        .OrderByDescending(g => g.DownloadsCount)
                        .Take(3)
                        .ToList();
                    Console.WriteLine("Топ-3 найпопулярніші багатокористувацькі гри:");
                    foreach (var g in top3MultiPlayer) Console.WriteLine($"{g.Name} - {g.DownloadsCount} продажів");
                    break;
                case "23":
                    var topSinglePlayer = context.Games
                        .Where(g => g.Type == GameType.SinglePlayer)
                        .OrderByDescending(g => g.DownloadsCount)
                        .FirstOrDefault();
                    if (topSinglePlayer != null)
                        Console.WriteLine($"Найпопулярніша однокористувацька гра: {topSinglePlayer.Name} - {topSinglePlayer.DownloadsCount} продажів");
                    else
                        Console.WriteLine("Немає однокористувацьких ігор.");
                    break;
                case "24":
                    var topMultiPlayer = context.Games
                        .Where(g => g.Type == GameType.MultiPlayer)
                        .OrderByDescending(g => g.DownloadsCount)
                        .FirstOrDefault();
                    if (topMultiPlayer != null)
                        Console.WriteLine($"Найпопулярніша багатокористувацька гра: {topMultiPlayer.Name} - {topMultiPlayer.DownloadsCount} продажів");
                    else
                        Console.WriteLine("Немає багатокористувацьких ігор.");
                    break;
                case "25":
                    var topGame = context.Games
                        .OrderByDescending(g => g.DownloadsCount)
                        .FirstOrDefault();
                    if (topGame != null)
                        Console.WriteLine($"Найпопулярніша гра: {topGame.Name} - {topGame.DownloadsCount} продажів");
                    else
                        Console.WriteLine("Немає ігор.");
                    break;
                case "26":
                    var zeroSalesGames = context.Games.Where(g => g.DownloadsCount == 0).ToList();
                    context.Games.RemoveRange(zeroSalesGames);
                    context.SaveChanges();
                    Console.WriteLine("Усі ігри з нульовою кількістю продажів видалено.");
                    break;
                case "27":
                    Console.Write("Введіть кількість продажів для видалення: ");
                    if (long.TryParse(Console.ReadLine(), out long salesToDelete))
                    {
                        var gamesToDelete = context.Games.Where(g => g.DownloadsCount == salesToDelete).ToList();
                        context.Games.RemoveRange(gamesToDelete);
                        context.SaveChanges();
                        Console.WriteLine($"Усі ігри з кількістю продажів {salesToDelete} видалено.");
                    }
                    else
                    {
                        Console.WriteLine("Невірне значення.");
                    }
                    break;
                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }
        }
    }
}