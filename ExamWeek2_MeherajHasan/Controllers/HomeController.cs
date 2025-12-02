using System.Diagnostics;
using ExamWeek2_MeherajHasan.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExamWeek2_MeherajHasan.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var books = new List<Book>
            {
                new Book { Id = 1, Title = "The Alchemist", Author = "Paulo Coelho" },
                new Book { Id = 2, Title = "1984", Author = "George Orwell" },
                new Book { Id = 3, Title = "To Kill a Mockingbird", Author = "Harper Lee" },
                new Book { Id = 4, Title = "Pride and Prejudice", Author = "Jane Austen" },
                new Book { Id = 5, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald" }
            };

            return View(books);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
