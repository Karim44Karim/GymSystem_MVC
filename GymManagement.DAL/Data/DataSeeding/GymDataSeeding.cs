using GymManagement.DAL.Data.DBContexts;
using GymManagement.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GymManagement.DAL.Data.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext, string seedFolerPath,ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>(seedFolerPath, "Plans.json");
                    if (plans.Any())
                    {
                        await dbContext.Plans.AddRangeAsync(plans, ct);
                        var result = await dbContext.SaveChangesAsync(ct);
                        logger.LogInformation($"Plans data seeded with Count = {result}.");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"An error occurred during data seeding: {ex.Message}");
            }
        }

        private static List<T> LoadDataFromJsonFile<T>(string seedFolderPath, string FileName)
        {

                var filePath = Path.Combine(seedFolderPath, FileName);
                if (!File.Exists(filePath)) throw new FileNotFoundException($"Seed data file not found: {filePath}");

                var data = File.ReadAllText(filePath);

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                };

                return  JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
        }
    }
}
