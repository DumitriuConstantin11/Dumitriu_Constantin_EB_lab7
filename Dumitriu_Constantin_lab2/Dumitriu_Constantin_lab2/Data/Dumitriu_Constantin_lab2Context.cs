using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Dumitriu_Constantin_lab2.Models;

namespace Dumitriu_Constantin_lab2.Data
{
    public class Dumitriu_Constantin_lab2Context : DbContext
    {
        public Dumitriu_Constantin_lab2Context (DbContextOptions<Dumitriu_Constantin_lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Dumitriu_Constantin_lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Dumitriu_Constantin_lab2.Models.Customer> Customer { get; set; } = default!;
        public DbSet<Dumitriu_Constantin_lab2.Models.Genre> Genre { get; set; } = default!;
        public DbSet<Dumitriu_Constantin_lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Dumitriu_Constantin_lab2.Models.Order> Order { get; set; } = default!;
    }
}
