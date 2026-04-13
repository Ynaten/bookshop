using Microsoft.AspNetCore.Mvc;
using BookShop.Models;

namespace BookShop.Controllers;

public class HomeController : Controller
{
    private readonly IBookRepository _books;

    public HomeController(IBookRepository books)
    {
        _books = books;
    }

    public IActionResult Index()
    {
        var featured = _books.GetAll().OrderByDescending(b => b.Likes).Take(4).ToList();
        return View(featured);
    }

    public IActionResult Contacts() => View();

    public IActionResult Error() => View();
}
