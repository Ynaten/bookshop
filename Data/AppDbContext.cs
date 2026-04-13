using Microsoft.EntityFrameworkCore;
using BookShop.Models;

namespace BookShop.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Book>     Books     { get; set; }
    public DbSet<CartItem> CartItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.Entity<Book>(e =>
        {
            e.ToTable("books");
            e.HasKey(b => b.Id);
            e.Property(b => b.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            e.Property(b => b.Title).HasColumnName("title").HasMaxLength(300).IsRequired();
            e.Property(b => b.Author).HasColumnName("author").HasMaxLength(200).IsRequired();
            e.Property(b => b.Year).HasColumnName("year");
            e.Property(b => b.Price).HasColumnName("price").HasColumnType("numeric(10,2)");
            e.Property(b => b.Stock).HasColumnName("stock");
            e.Property(b => b.Genre).HasColumnName("genre").HasMaxLength(100);
            e.Property(b => b.AgeCategory).HasColumnName("age_category").HasMaxLength(10);
            e.Property(b => b.ImageFile).HasColumnName("image_file").HasMaxLength(200);
            e.Property(b => b.Description).HasColumnName("description").HasMaxLength(2000);
            e.Property(b => b.Likes).HasColumnName("likes");
            e.Property(b => b.Dislikes).HasColumnName("dislikes");
            e.Property(b => b.CoverBase64).HasColumnName("cover_base64");
        });

        
        modelBuilder.Entity<CartItem>(e =>
        {
            e.ToTable("cart_items");
            e.HasKey(c => c.Id);
            e.Property(c => c.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            e.Property(c => c.SessionKey).HasColumnName("session_key").HasMaxLength(100).IsRequired();
            e.Property(c => c.BookId).HasColumnName("book_id");
            e.Property(c => c.Title).HasColumnName("title").HasMaxLength(300);
            e.Property(c => c.Author).HasColumnName("author").HasMaxLength(200);
            e.Property(c => c.Price).HasColumnName("price").HasColumnType("numeric(10,2)");
            e.Property(c => c.ImageFile).HasColumnName("image_file").HasMaxLength(200);
            e.Property(c => c.CoverBase64).HasColumnName("cover_base64");

            
            e.HasIndex(c => new { c.SessionKey, c.BookId }).IsUnique();
        });

        
        modelBuilder.Entity<Book>().HasData(
            new Book { Id=1,  Title="Война и мир",                      Author="Лев Толстой",                    Year=1869, Price=1200, Stock=5,  Genre="Классика",   AgeCategory="12+", ImageFile="1.jpeg", Description="Роман-эпопея о российском обществе в эпоху войн с Наполеоном.", Likes=47, Dislikes=3 },
            new Book { Id=2,  Title="Преступление и наказание",          Author="Фёдор Достоевский",              Year=1866, Price=950,  Stock=3,  Genre="Классика",   AgeCategory="16+", ImageFile="2.webp", Description="Роман о студенте Раскольникове, совершившем убийство.", Likes=38, Dislikes=5 },
            new Book { Id=3,  Title="Мастер и Маргарита",                Author="Михаил Булгаков",                Year=1967, Price=1100, Stock=8,  Genre="Фантастика", AgeCategory="16+", ImageFile="3.png",  Description="Визит дьявола в советскую Москву переплетается с историей Понтия Пилата.", Likes=62, Dislikes=4 },
            new Book { Id=4,  Title="1984",                              Author="Джордж Оруэлл",                  Year=1949, Price=800,  Stock=10, Genre="Фантастика", AgeCategory="16+", ImageFile="4.jpg",  Description="Антиутопия: тоталитарное общество под наблюдением Большого Брата.", Likes=75, Dislikes=6 },
            new Book { Id=5,  Title="Улисс",                             Author="Джеймс Джойс",                   Year=1922, Price=1300, Stock=2,  Genre="Роман",      AgeCategory="18+", ImageFile="5.webp", Description="Один день в Дублине глазами Леопольда Блума — модернистский шедевр.", Likes=19, Dislikes=12 },
            new Book { Id=6,  Title="Анна Каренина",                     Author="Лев Толстой",                    Year=1878, Price=1000, Stock=4,  Genre="Классика",   AgeCategory="12+", ImageFile="6.jpg",  Description="Трагическая история замужней женщины, полюбившей офицера Вронского.", Likes=41, Dislikes=7 },
            new Book { Id=7,  Title="Собачье сердце",                    Author="Михаил Булгаков",                Year=1925, Price=550,  Stock=6,  Genre="Фантастика", AgeCategory="12+", ImageFile="7.jpg",  Description="Профессор пересаживает человеческий гипофиз бездомной собаке.", Likes=53, Dislikes=2 },
            new Book { Id=8,  Title="Три товарища",                      Author="Эрих Мария Ремарк",              Year=1936, Price=480,  Stock=9,  Genre="Роман",      AgeCategory="16+", ImageFile="8.jpeg", Description="Дружба трёх ветеранов Первой мировой в Германии 1920-х годов.", Likes=58, Dislikes=3 },
            new Book { Id=9,  Title="Убийство в Восточном экспрессе",    Author="Агата Кристи",                   Year=1934, Price=690,  Stock=7,  Genre="Детектив",   AgeCategory="12+", ImageFile="1.jpeg", Description="Эркюль Пуаро расследует убийство в заснеженном поезде.", Likes=66, Dislikes=2 },
            new Book { Id=10, Title="Шерлок Холмс. Рассказы",           Author="Артур Конан Дойл",               Year=1892, Price=540,  Stock=12, Genre="Детектив",   AgeCategory="12+", ImageFile="2.webp", Description="Лучшие дела великого детектива с Бейкер-стрит.", Likes=80, Dislikes=4 },
            new Book { Id=11, Title="Десять негритят",                   Author="Агата Кристи",                   Year=1939, Price=610,  Stock=5,  Genre="Детектив",   AgeCategory="16+", ImageFile="3.png",  Description="Десять незнакомцев приглашены на остров — и начинают погибать.", Likes=71, Dislikes=5 },
            new Book { Id=12, Title="Имя розы",                          Author="Умберто Эко",                    Year=1980, Price=890,  Stock=4,  Genre="Детектив",   AgeCategory="16+", ImageFile="4.jpg",  Description="Средневековый монастырь, таинственные смерти и поиск запретной книги.", Likes=44, Dislikes=9 },
            new Book { Id=13, Title="Великий Гэтсби",                    Author="Фрэнсис Скотт Фицджеральд",      Year=1925, Price=750,  Stock=8,  Genre="Роман",      AgeCategory="16+", ImageFile="5.webp", Description="История богача Гэтсби, одержимого прошлым и утраченной любовью.", Likes=55, Dislikes=6 },
            new Book { Id=14, Title="На западном фронте без перемен",    Author="Эрих Мария Ремарк",              Year=1929, Price=580,  Stock=6,  Genre="Роман",      AgeCategory="16+", ImageFile="6.jpg",  Description="Правда о Первой мировой глазами молодого немецкого солдата.", Likes=63, Dislikes=4 },
            new Book { Id=15, Title="Над пропастью во ржи",              Author="Джером Сэлинджер",               Year=1951, Price=620,  Stock=9,  Genre="Роман",      AgeCategory="16+", ImageFile="7.jpg",  Description="Подростковый бунт и поиск себя в послевоенной Америке.", Likes=48, Dislikes=11 },
            new Book { Id=16, Title="Сто лет одиночества",               Author="Габриэль Гарсиа Маркес",         Year=1967, Price=1050, Stock=5,  Genre="Роман",      AgeCategory="16+", ImageFile="8.jpeg", Description="История семьи Буэндиа на протяжении семи поколений.", Likes=57, Dislikes=7 },
            new Book { Id=17, Title="Портрет Дориана Грея",              Author="Оскар Уайлд",                    Year=1890, Price=680,  Stock=7,  Genre="Классика",   AgeCategory="16+", ImageFile="1.jpeg", Description="Юноша продаёт душу за вечную молодость — портрет стареет вместо него.", Likes=72, Dislikes=3 },
            new Book { Id=18, Title="Дюна",                              Author="Фрэнк Герберт",                  Year=1965, Price=1150, Stock=11, Genre="Фантастика", AgeCategory="16+", ImageFile="2.webp", Description="Эпическая история о пустынной планете Арракис и пряности мелеанж.", Likes=89, Dislikes=5 },
            new Book { Id=19, Title="Автостопом по галактике",           Author="Дуглас Адамс",                   Year=1979, Price=720,  Stock=8,  Genre="Фантастика", AgeCategory="12+", ImageFile="3.png",  Description="Земля уничтожена ради строительства шоссе — и это только начало.", Likes=94, Dislikes=3 },
            new Book { Id=20, Title="Солярис",                           Author="Станислав Лем",                  Year=1961, Price=830,  Stock=4,  Genre="Фантастика", AgeCategory="16+", ImageFile="4.jpg",  Description="Учёные пытаются установить контакт с живым океаном далёкой планеты.", Likes=46, Dislikes=8 },
            new Book { Id=21, Title="Foundation (Основание)",            Author="Айзек Азимов",                   Year=1951, Price=910,  Stock=6,  Genre="Фантастика", AgeCategory="12+", ImageFile="5.webp", Description="Математик предсказывает крах галактической цивилизации.", Likes=77, Dislikes=4 },
            new Book { Id=22, Title="Пикник на обочине",                 Author="Братья Стругацкие",              Year=1972, Price=760,  Stock=9,  Genre="Фантастика", AgeCategory="16+", ImageFile="6.jpg",  Description="После визита инопланетян на Земле остаются опасные «Зоны».", Likes=83, Dislikes=3 },
            new Book { Id=23, Title="Маленький принц",                   Author="Антуан де Сент-Экзюпери",        Year=1943, Price=490,  Stock=15, Genre="Классика",   AgeCategory="0+",  ImageFile="7.jpg",  Description="Сказка о маленьком принце с другой планеты и его розе.", Likes=97, Dislikes=1 },
            new Book { Id=24, Title="Алиса в стране чудес",              Author="Льюис Кэрролл",                  Year=1865, Price=420,  Stock=13, Genre="Фантастика", AgeCategory="6+",  ImageFile="8.jpeg", Description="Девочка падает в кроличью нору и попадает в абсурдный мир.", Likes=88, Dislikes=2 }
        );
    }
}
