using Microsoft.EntityFrameworkCore;
using Dumitriu_Constantin_lab2.Models;
namespace Dumitriu_Constantin_lab2.Data
{
    public static class DbInitializer
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new Dumitriu_Constantin_lab2Context(
                serviceProvider.GetRequiredService<
                    DbContextOptions<Dumitriu_Constantin_lab2Context>>()))
            {
                if (context.Book.Any())
                {
                    return; // DB has been seeded
                }
                //context.Book.AddRange(
                //    new Book { Title = "Baltagul", Author = "Mihail Sadoveanu", Price = Decimal.Parse("22") },
                //    new Book { Title = "Enigma Otiliei", Author = "George Calinescu", Price = Decimal.Parse("18") },
                //    new Book { Title = "Maytreia", Author = "Mircea Eliade", Price = Decimal.Parse("27") }
                //    );
                //context.Genre.AddRange(
                //    new Genre { Name = "Roman" },
                //    new Genre { Name = "Nuvela" },
                //    new Genre { Name = "Poezie" }
                //    );
                //context.Customer.AddRange(
                //    new Customer { Name = "Popescu Marcela", Address = "Str. Lalelelor, Nr. 5", BirthDate = DateTime.Parse("1995-04-12") },
                //    new Customer { Name = "Ionescu Andrei", Address = "Str. Florilor, Nr. 10", BirthDate = DateTime.Parse("1988-11-23") }
                //    );
                //context.SaveChanges();
            }

        }
    }
}
