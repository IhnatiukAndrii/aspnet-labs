using Microsoft.EntityFrameworkCore;

namespace NewsStore.Models
{
    public static class SeedData
    {
        public static void EnsurePopulated(IApplicationBuilder app)
        {
            NewsDbContext context = app.ApplicationServices
                .CreateScope().ServiceProvider.GetRequiredService<NewsDbContext>();

            if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();
            }

            if (!context.Articles.Any())
            {
                context.Articles.AddRange(
                    new Article { Title = "Відкриття нового стадіону", Description = "Сьогодні в центрі міста відбулося урочисте відкриття...", Category = "Спорт", Rating = 4.5m },
                    new Article { Title = "Реліз нової версії .NET 9", Description = "Компанія Microsoft випустила нову версію платформи...", Category = "Технології", Rating = 4.9m },
                    new Article { Title = "Фестиваль вуличної їжі", Description = "На вихідних у парку пройде щорічний фестиваль...", Category = "Події", Rating = 4.2m },
                    new Article { Title = "Зміни в податковому законодавстві", Description = "Парламент ухвалив нові правки до податкового кодексу...", Category = "Політика", Rating = 3.8m },
                    new Article { Title = "Місія на Марс успішно стартувала", Description = "Ракета з новим марсоходом успішно вийшла на орбіту...", Category = "Наука", Rating = 5.0m }
                );
                context.SaveChanges();
            }
        }
    }
}
