using Microsoft.AspNetCore.Mvc;
using BookShop.Models;

namespace BookShop.Controllers;

public class CartController : Controller
{
    private readonly ICartRepository _cart;
    private readonly IBookRepository _books;

    public CartController(ICartRepository cart, IBookRepository books)
    {
        _cart  = cart;
        _books = books;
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
        var items = _cart.GetCart(CartKey);
        ViewBag.Total = items.Sum(i => i.Price);
        return View(items);
    }

    [HttpGet]
    public IActionResult Count()
    {
        return Json(new { count = _cart.GetCart(CartKey).Count });
    }

    
    [HttpPost]
    public IActionResult Add([FromBody] AddToCartRequest req)
    {
        var book = _books.GetById(req.BookId);
        if (book == null) return NotFound(new { error = "Книга не найдена" });

        bool added = _cart.AddToCart(CartKey, book);
        var items  = _cart.GetCart(CartKey);

        return Json(new
        {
            success      = true,
            alreadyInCart = !added,
            message      = added ? $"«{book.Title}» добавлена в корзину" : $"«{book.Title}» уже в корзине",
            cartCount    = items.Count,
            cartTotal    = items.Sum(i => i.Price),
            bookId       = book.Id
        });
    }

    
    [HttpPost]
    public IActionResult Remove([FromBody] RemoveRequest req)
    {
        _cart.RemoveFromCart(CartKey, req.BookId);
        var items = _cart.GetCart(CartKey);
        return Json(new
        {
            success   = true,
            bookId    = req.BookId,
            cartCount = items.Count,
            cartTotal = items.Sum(i => i.Price)
        });
    }

    
    [HttpPost]
    public IActionResult Clear()
    {
        _cart.ClearCart(CartKey);
        return Json(new { success = true, message = "Корзина очищена", cartCount = 0, cartTotal = 0 });
    }
}

public record AddToCartRequest(int BookId);
public record RemoveRequest(int BookId);
