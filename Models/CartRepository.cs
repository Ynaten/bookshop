using BookShop.Data;

namespace BookShop.Models;

public interface ICartRepository
{
    List<CartItem> GetCart(string sessionKey);
    bool AddToCart(string sessionKey, Book book);   
    bool RemoveFromCart(string sessionKey, int bookId);
    bool ClearCart(string sessionKey);
    bool IsInCart(string sessionKey, int bookId);
}

public class EfCartRepository : ICartRepository
{
    private readonly AppDbContext _db;
    public EfCartRepository(AppDbContext db) { _db = db; }

    public List<CartItem> GetCart(string sessionKey) =>
        _db.CartItems.Where(c => c.SessionKey == sessionKey).ToList();

    public bool AddToCart(string sessionKey, Book book)
    {
        if (_db.CartItems.Any(c => c.SessionKey == sessionKey && c.BookId == book.Id))
            return false; 

        _db.CartItems.Add(new CartItem
        {
            SessionKey  = sessionKey,
            BookId      = book.Id,
            Title       = book.Title,
            Author      = book.Author,
            Price       = book.Price,
            ImageFile   = book.ImageFile,
            CoverBase64 = book.CoverBase64
        });
        _db.SaveChanges();
        return true;
    }

    public bool RemoveFromCart(string sessionKey, int bookId)
    {
        var item = _db.CartItems.FirstOrDefault(c => c.SessionKey == sessionKey && c.BookId == bookId);
        if (item == null) return false;
        _db.CartItems.Remove(item);
        _db.SaveChanges();
        return true;
    }

    public bool ClearCart(string sessionKey)
    {
        var items = _db.CartItems.Where(c => c.SessionKey == sessionKey).ToList();
        _db.CartItems.RemoveRange(items);
        _db.SaveChanges();
        return true;
    }

    public bool IsInCart(string sessionKey, int bookId) =>
        _db.CartItems.Any(c => c.SessionKey == sessionKey && c.BookId == bookId);
}
