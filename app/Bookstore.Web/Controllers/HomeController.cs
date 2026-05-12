using System.Diagnostics;
using Bookstore.Domain.Books;
using Bookstore.Web.ViewModel;
using Bookstore.Web.ViewModel.Home;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Web.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly IBookService bookService;

        public HomeController(IBookService bookService)
        {
            this.bookService = bookService;
        }

        public async Task<IActionResult> Index()
        {
            var books = await bookService.ListBestSellingBooksAsync(4);
            return View(new HomeIndexViewModel(books));
        }

        public IActionResult Privacy() => View();

        public IActionResult Search() => RedirectToAction("Index", "Search");

        public IActionResult Cart() => RedirectToAction("Index", "ShoppingCart");

        public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id });
    }
}
