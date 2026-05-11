using FILMES_MVC.contexts;
using FILMES_MVC.Models;

namespace FILMES_MVC.Repositories
{
    public class FilmeRepository
    {
        private readonly FilmeDBcontext _context;

        public FilmeRepository(FilmeDBcontext context)
        {
            _context = context;
        }

        public List<Filmes> ObterTodos()
        {
            return _context.Filmes.ToList();
        }

        public void Adicionar(Filmes filme)
        {
            _context.Filmes.Add(filme);

            _context.SaveChanges();
        }
    }
}