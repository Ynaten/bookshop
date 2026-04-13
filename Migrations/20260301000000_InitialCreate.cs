using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BookShop.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "books",
                columns: table => new
                {
                    id          = table.Column<int>(type: "integer", nullable: false)
                                       .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    title       = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    author      = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    year        = table.Column<int>(type: "integer", nullable: false),
                    price       = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    stock       = table.Column<int>(type: "integer", nullable: false),
                    genre       = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    age_category = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    image_file  = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    likes       = table.Column<int>(type: "integer", nullable: false),
                    dislikes    = table.Column<int>(type: "integer", nullable: false),
                    cover_base64 = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_books", x => x.id));

            migrationBuilder.CreateTable(
                name: "cart_items",
                columns: table => new
                {
                    id          = table.Column<int>(type: "integer", nullable: false)
                                       .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    session_key  = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    book_id      = table.Column<int>(type: "integer", nullable: false),
                    title        = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    author       = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    price        = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    image_file   = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    cover_base64 = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_cart_items", x => x.id));

            migrationBuilder.CreateIndex(
                name: "IX_cart_items_session_key_book_id",
                table: "cart_items",
                columns: new[] { "session_key", "book_id" },
                unique: true);

            // Seed: начальные книги
            migrationBuilder.InsertData(table: "books",
                columns: new[] { "title","author","year","price","stock","genre","age_category","image_file","description","likes","dislikes" },
                values: new object[,]
                {
                    { "Война и мир",                    "Лев Толстой",                 1869, 1200m, 5,  "Классика",   "12+", "1.jpeg", "Роман-эпопея о российском обществе в эпоху войн с Наполеоном.",              47, 3  },
                    { "Преступление и наказание",        "Фёдор Достоевский",           1866, 950m,  3,  "Классика",   "16+", "2.webp", "Роман о студенте Раскольникове, совершившем убийство.",                       38, 5  },
                    { "Мастер и Маргарита",              "Михаил Булгаков",             1967, 1100m, 8,  "Фантастика", "16+", "3.png",  "Визит дьявола в советскую Москву переплетается с историей Понтия Пилата.",   62, 4  },
                    { "1984",                           "Джордж Оруэлл",               1949, 800m,  10, "Фантастика", "16+", "4.jpg",  "Антиутопия: тоталитарное общество под наблюдением Большого Брата.",          75, 6  },
                    { "Улисс",                          "Джеймс Джойс",                1922, 1300m, 2,  "Роман",      "18+", "5.webp", "Один день в Дублине глазами Леопольда Блума — модернистский шедевр.",         19, 12 },
                    { "Анна Каренина",                  "Лев Толстой",                 1878, 1000m, 4,  "Классика",   "12+", "6.jpg",  "Трагическая история замужней женщины, полюбившей офицера Вронского.",         41, 7  },
                    { "Собачье сердце",                 "Михаил Булгаков",             1925, 550m,  6,  "Фантастика", "12+", "7.jpg",  "Профессор пересаживает человеческий гипофиз бездомной собаке.",               53, 2  },
                    { "Три товарища",                   "Эрих Мария Ремарк",           1936, 480m,  9,  "Роман",      "16+", "8.jpeg", "Дружба трёх ветеранов Первой мировой в Германии 1920-х годов.",               58, 3  },
                    { "Убийство в Восточном экспрессе", "Агата Кристи",                1934, 690m,  7,  "Детектив",   "12+", "1.jpeg", "Эркюль Пуаро расследует убийство в заснеженном поезде.",                      66, 2  },
                    { "Шерлок Холмс. Рассказы",         "Артур Конан Дойл",            1892, 540m,  12, "Детектив",   "12+", "2.webp", "Лучшие дела великого детектива с Бейкер-стрит.",                              80, 4  },
                    { "Десять негритят",                "Агата Кристи",                1939, 610m,  5,  "Детектив",   "16+", "3.png",  "Десять незнакомцев приглашены на остров — и начинают погибать.",              71, 5  },
                    { "Имя розы",                       "Умберто Эко",                 1980, 890m,  4,  "Детектив",   "16+", "4.jpg",  "Средневековый монастырь, таинственные смерти и поиск запретной книги.",       44, 9  },
                    { "Великий Гэтсби",                 "Фрэнсис Скотт Фицджеральд",   1925, 750m,  8,  "Роман",      "16+", "5.webp", "История богача Гэтсби, одержимого прошлым и утраченной любовью.",            55, 6  },
                    { "На западном фронте без перемен", "Эрих Мария Ремарк",           1929, 580m,  6,  "Роман",      "16+", "6.jpg",  "Правда о Первой мировой глазами молодого немецкого солдата.",                 63, 4  },
                    { "Над пропастью во ржи",           "Джером Сэлинджер",            1951, 620m,  9,  "Роман",      "16+", "7.jpg",  "Подростковый бунт и поиск себя в послевоенной Америке.",                      48, 11 },
                    { "Сто лет одиночества",            "Габриэль Гарсиа Маркес",      1967, 1050m, 5,  "Роман",      "16+", "8.jpeg", "История семьи Буэндиа на протяжении семи поколений.",                         57, 7  },
                    { "Портрет Дориана Грея",           "Оскар Уайлд",                 1890, 680m,  7,  "Классика",   "16+", "1.jpeg", "Юноша продаёт душу за вечную молодость — портрет стареет вместо него.",       72, 3  },
                    { "Дюна",                           "Фрэнк Герберт",               1965, 1150m, 11, "Фантастика", "16+", "2.webp", "Эпическая история о пустынной планете Арракис и пряности мелеанж.",           89, 5  },
                    { "Автостопом по галактике",        "Дуглас Адамс",                1979, 720m,  8,  "Фантастика", "12+", "3.png",  "Земля уничтожена ради строительства шоссе — и это только начало.",            94, 3  },
                    { "Солярис",                        "Станислав Лем",               1961, 830m,  4,  "Фантастика", "16+", "4.jpg",  "Учёные пытаются установить контакт с живым океаном далёкой планеты.",         46, 8  },
                    { "Foundation (Основание)",         "Айзек Азимов",                1951, 910m,  6,  "Фантастика", "12+", "5.webp", "Математик предсказывает крах галактической цивилизации.",                     77, 4  },
                    { "Пикник на обочине",              "Братья Стругацкие",           1972, 760m,  9,  "Фантастика", "16+", "6.jpg",  "После визита инопланетян на Земле остаются опасные «Зоны».",                  83, 3  },
                    { "Маленький принц",                "Антуан де Сент-Экзюпери",     1943, 490m,  15, "Классика",   "0+",  "7.jpg",  "Сказка о маленьком принце с другой планеты и его розе.",                      97, 1  },
                    { "Алиса в стране чудес",           "Льюис Кэрролл",               1865, 420m,  13, "Фантастика", "6+",  "8.jpeg", "Девочка падает в кроличью нору и попадает в абсурдный мир.",                  88, 2  }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "books");
            migrationBuilder.DropTable(name: "cart_items");
        }
    }
}
