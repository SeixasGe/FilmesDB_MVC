using FILMES_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace FILMES_MVC.contexts
{
    public class FilmeDBcontext : DbContext
    {
        public FilmeDBcontext(DbContextOptions<FilmeDBcontext> options)
            : base(options)
        {
        }

        public DbSet<Filmes> Filmes { get; set; }
    }
}