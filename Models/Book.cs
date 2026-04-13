namespace BookShop.Models;

public class Book
{
    public int     Id          { get; set; }
    public string  Title       { get; set; } = "";
    public string  Author      { get; set; } = "";
    public int     Year        { get; set; }
    public decimal Price       { get; set; }
    public int     Stock       { get; set; }
    public string  Genre       { get; set; } = "";
    public string  AgeCategory { get; set; } = "";
    public string  ImageFile   { get; set; } = "";
    public string  Description { get; set; } = "";
    public int     Likes       { get; set; }
    public int     Dislikes    { get; set; }
    public string? CoverBase64 { get; set; }  
}

public class CartItem
{
    public int     Id          { get; set; }
    public string  SessionKey  { get; set; } = "";   
    public int     BookId      { get; set; }
    public string  Title       { get; set; } = "";
    public string  Author      { get; set; } = "";
    public decimal Price       { get; set; }
    public string  ImageFile   { get; set; } = "";
    public string? CoverBase64 { get; set; }
}


public class BookFilterModel
{
    public string?  Search      { get; set; }
    public string?  Genre       { get; set; }
    public string?  AgeCategory { get; set; }
    public decimal? PriceFrom   { get; set; }
    public decimal? PriceTo     { get; set; }
    public string   SortBy      { get; set; } = "stock";
    public int      Page        { get; set; } = 1;
    public int      PageSize    { get; set; } = 8;
}

public class AddBookModel
{
    public string  Title       { get; set; } = "";
    public string  Author      { get; set; } = "";
    public int     Year        { get; set; }
    public decimal Price       { get; set; }
    public int     Stock       { get; set; }
    public string  Genre       { get; set; } = "";
    public string  AgeCategory { get; set; } = "";
    public string  Description { get; set; } = "";
    public string? CoverBase64 { get; set; }
}
