using GymManagement.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GymManagement.DAL.Data.DBContexts
{
    public class GymDbContextSeed
    {
        public static bool Seed(GymDbContext dbContext)
        {
            var transaction = dbContext.Database.BeginTransaction();
            try
            {
                dbContext.Database.Migrate();
                bool hasPlans = dbContext.Plans.Any();

                if (hasPlans) return false;
                else
                {
                    //var plans = LoadDataFromJson<Plan>(Path.Combine(AppContext.BaseDirectory,"Data","SeedData", "plans.json"));
                    var plans = new List<Plan>()
                        {
                            new Plan
                            {
                                Name = "Basic Plan",
                                Description = "Access to the gym during regular operating hours.",
                                DurationDays = 30,
                                Price = 300,
                                IsActive = true
                            },
                            new Plan
                            {
                                Name = "Standard Plan",
                                Description = "Unlimited gym access for three months with one free fitness assessment.",
                                DurationDays = 60,
                                Price = 500,
                                IsActive = false
                            },
                            new Plan
                            {
                                Name = "Premium Plan",
                                Description = "Unlimited access to gym facilities, group classes, and personal training discounts.",
                                DurationDays = 90,
                                Price = 900,
                                IsActive = false
                            },
                            new Plan
                            {
                                Name = "Annual Plan",
                                Description = "Discounted membership for students with valid identification.",
                                DurationDays = 365,
                                Price = 3000,
                                IsActive = true
                            }
                        };
                    dbContext.Plans.AddRange(plans);
                }
                dbContext.SaveChanges();
                transaction.Commit();
                return true;

            } catch (Exception ex)
            {
                Console.WriteLine(ex);
                transaction.Rollback();
                return false;
            }
        }

        private static List<T> LoadDataFromJson<T>(string filepath)
        {
            if(!File.Exists(filepath)) throw new FileNotFoundException("File Not Found");
            Console.WriteLine("=======================");
            Console.WriteLine("=======================");
            Console.WriteLine("=======================");
            Console.WriteLine("=======================");
            Console.WriteLine(filepath);
            Console.WriteLine("=======================");
            Console.WriteLine("=======================");
            Console.WriteLine("=======================");
            Console.WriteLine("=======================");
            string data  = File.ReadAllText(filepath);
            var Options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true,
            };
            return JsonSerializer.Deserialize<List<T>>(data, Options) ?? new List<T>();
        }

        
    }
}
