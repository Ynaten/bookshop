using Microsoft.AspNetCore.Mvc;
using BookShop.Models;

namespace BookShop.Controllers;

public class CatalogController : Controller
{
    private readonly IBookRepository _books;
    private readonly ICartRepository _cart;

    public CatalogController(IBookRepository books, ICartRepository cart)
    {
        _books = books;
        _cart  = cart;
    }

    private string CartKey
    {
        get
        {
            const string key = "CartSessionKey";
            var id = HttpContext.Session.GetString(key);
            if (string.IsNullOrEmpty(id))
            {
                id = Guid.NewGuid().ToString();
                HttpContext.Session.SetString(key, id);
            }
            return id;
        }
    }

    public IActionResult Index()
    {
        var filter  = new BookFilterModel { Page = 1, PageSize = 8 };
        var items   = _books.Filter(filter, out int total).ToList();
        var cartIds = _cart.GetCart(CartKey).Select(i => i.BookId).ToHashSet();

        ViewBag.TotalCount = total;
        ViewBag.Page       = 1;
        ViewBag.PageSize   = 8;
        ViewBag.CartIds    = cartIds;
        return View(items);
    }

    [HttpGet]
    public IActionResult Filter(BookFilterModel filter)
    {
        var items   = _books.Filter(filter, out int total).ToList();
        var cartIds = _cart.GetCart(CartKey).Select(i => i.BookId).ToHashSet();

        return Json(new
        {
            books = items.Select(b => new
            {
                b.Id, b.Title, b.Author, b.Year, b.Price, b.Stock,
                b.Genre, b.AgeCategory, b.ImageFile,
                coverBase64 = b.CoverBase64,
                b.Likes, b.Dislikes,
                inCart = cartIds.Contains(b.Id)
            }),
            totalCount = total,
            page       = filter.Page,
            pageSize   = filter.PageSize,
            hasMore    = (filter.Page * filter.PageSize) < total
        });
    }

    public IActionResult Details(int id)
    {
        var book = _books.GetById(id);
        if (book == null) return NotFound();
        ViewBag.InCart = _cart.IsInCart(CartKey, id);
        return View(book);
    }

    public IActionResult AddBook() => View();

    [HttpPost]
    public IActionResult AddBook([FromBody] AddBookModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Title) || model.Title.Length < 3)
            return BadRequest(new { error = "Название — минимум 3 символа" });
        if (string.IsNullOrWhiteSpace(model.Author))
            return BadRequest(new { error = "Укажите автора" });
        if (model.Year < 1500 || model.Year > DateTime.Now.Year)
            return BadRequest(new { error = $"Год от 1500 до {DateTime.Now.Year}" });
        if (model.Price <= 0 || model.Price > 50000)
            return BadRequest(new { error = "Цена от 1 до 50 000 ₽" });
        if (model.Stock < 0 || model.Stock > 999)
            return BadRequest(new { error = "Количество от 0 до 999" });

        var book = _books.Add(model);
        return Json(new { success = true, book = new { book.Id, book.Title, book.Author, book.Price, book.Stock } });
    }

    [HttpPost]
    public IActionResult Rate([FromBody] RateRequest req)
    {
        if (!_books.UpdateRating(req.BookId, req.IsLike, req.Undo)) return NotFound();
        var book = _books.GetById(req.BookId)!;
        return Json(new { success = true, likes = book.Likes, dislikes = book.Dislikes });
    }
}

public record RateRequest(int BookId, bool IsLike, bool Undo = false);
