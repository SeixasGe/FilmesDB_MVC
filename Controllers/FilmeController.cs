using FILMES_MVC.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FILMES_MVC.Controllers
{
    public class FilmeController : Controller
    {
        private readonly FilmeRepository _repository;

        public FilmeController(FilmeRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var filmes = _repository.ObterTodos();

            return View(filmes);
        }
    }
}