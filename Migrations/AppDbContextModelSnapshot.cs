using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace BookShop.Migrations
{
    [DbContext(typeof(BookShop.Data.AppDbContext))]
    partial class AppDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder.HasAnnotation("ProductVersion", "8.0.0")
                        .HasAnnotation("Relational:MaxIdentifierLength", 63);

            modelBuilder.Entity("BookShop.Models.Book", b =>
            {
                b.Property<int>("Id").HasColumnName("id").UseIdentityAlwaysColumn();
                b.Property<string>("Title").IsRequired().HasMaxLength(300).HasColumnName("title");
                b.Property<string>("Author").IsRequired().HasMaxLength(200).HasColumnName("author");
                b.Property<int>("Year").HasColumnName("year");
                b.Property<decimal>("Price").HasColumnType("numeric(10,2)").HasColumnName("price");
                b.Property<int>("Stock").HasColumnName("stock");
                b.Property<string>("Genre").HasMaxLength(100).HasColumnName("genre").IsRequired();
                b.Property<string>("AgeCategory").HasMaxLength(10).HasColumnName("age_category").IsRequired();
                b.Property<string>("ImageFile").HasMaxLength(200).HasColumnName("image_file").IsRequired();
                b.Property<string>("Description").HasMaxLength(2000).HasColumnName("description").IsRequired();
                b.Property<int>("Likes").HasColumnName("likes");
                b.Property<int>("Dislikes").HasColumnName("dislikes");
                b.Property<string?>("CoverBase64").HasColumnName("cover_base64");
                b.HasKey("Id");
                b.ToTable("books");
            });

            modelBuilder.Entity("BookShop.Models.CartItem", b =>
            {
                b.Property<int>("Id").HasColumnName("id").UseIdentityAlwaysColumn();
                b.Property<string>("SessionKey").IsRequired().HasMaxLength(100).HasColumnName("session_key");
                b.Property<int>("BookId").HasColumnName("book_id");
                b.Property<string>("Title").HasMaxLength(300).HasColumnName("title").IsRequired();
                b.Property<string>("Author").HasMaxLength(200).HasColumnName("author").IsRequired();
                b.Property<decimal>("Price").HasColumnType("numeric(10,2)").HasColumnName("price");
                b.Property<string>("ImageFile").HasMaxLength(200).HasColumnName("image_file").IsRequired();
                b.Property<string?>("CoverBase64").HasColumnName("cover_base64");
                b.HasKey("Id");
                b.HasIndex("SessionKey", "BookId").IsUnique();
                b.ToTable("cart_items");
            });
#pragma warning restore 612, 618
        }
    }
}
