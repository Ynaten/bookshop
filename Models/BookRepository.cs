using Microsoft.EntityFrameworkCore;
using BookShop.Data;

namespace BookShop.Models;

public interface IBookRepository
{
    IEnumerable<Book> GetAll();
    Book? GetById(int id);
    IEnumerable<Book> Filter(BookFilterModel filter, out int totalCount);
    Book Add(AddBookModel model);
    bool UpdateRating(int id, bool isLike, bool undo = false);
}

public class EfBookRepository : IBookRepository
{
    private readonly AppDbContext _db;
    public EfBookRepository(AppDbContext db) { _db = db; }

    public IEnumerable<Book> GetAll() => _db.Books.AsNoTracking().ToList();

    public Book? GetById(int id) => _db.Books.AsNoTracking().FirstOrDefault(b => b.Id == id);

    public IEnumerable<Book> Filter(BookFilterModel filter, out int totalCount)
    {
        var query = _db.Books.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var s = filter.Search.ToLower();
            query = query.Where(b => b.Title.ToLower().Contains(s) || b.Author.ToLower().Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(filter.Genre) && filter.Genre != "all")
            query = query.Where(b => b.Genre == filter.Genre);

        if (!string.IsNullOrWhiteSpace(filter.AgeCategory) && filter.AgeCategory != "all")
            query = query.Where(b => b.AgeCategory == filter.AgeCategory);

        if (filter.PriceFrom.HasValue) query = query.Where(b => b.Price >= filter.PriceFrom.Value);
        if (filter.PriceTo.HasValue)   query = query.Where(b => b.Price <= filter.PriceTo.Value);

        query = filter.SortBy switch
        {
            "price_asc"  => query.OrderBy(b => b.Price),
            "price_desc" => query.OrderByDescending(b => b.Price),
            "year"       => query.OrderByDescending(b => b.Year),
            _            => query.OrderByDescending(b => b.Stock)
        };

        totalCount = query.Count();
        return query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToList();
    }

    public Book Add(AddBookModel model)
    {
        var book = new Book
        {
            Title       = model.Title,
            Author      = model.Author,
            Year        = model.Year,
            Price       = model.Price,
            Stock       = model.Stock,
            Genre       = model.Genre,
            AgeCategory = model.AgeCategory,
            Description = model.Description,
            ImageFile   = "",
            CoverBase64 = model.CoverBase64,
            Likes = 0, Dislikes = 0
        };
        _db.Books.Add(book);
        _db.SaveChanges();
        return book;
    }

    public bool UpdateRating(int id, bool isLike, bool undo = false)
    {
        var book = _db.Books.Find(id);
        if (book == null) return false;
        if (isLike)
            book.Likes    = Math.Max(0, book.Likes    + (undo ? -1 : 1));
        else
            book.Dislikes = Math.Max(0, book.Dislikes + (undo ? -1 : 1));
        _db.SaveChanges();
        return true;
    }
}
