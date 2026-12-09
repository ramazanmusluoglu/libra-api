namespace Libra.Domain.Entities
{
    public sealed class Book : Entity<int>, IAuditable
    {
        private Book()
        {
            //EF Core kullanacak.
        }

        public Book(
            string name,
            string slug,
            int bookSubCategoryId,
            int authorId,
            string isbn,
            int pageSize)
        {
            SetDetails(
                name,
                slug,
                bookSubCategoryId,
                authorId,
                isbn,
                pageSize);
        }

        public void Update(
            string name,
            string slug,
            int bookSubCategoryId,
            int authorId,
            string isbn,
            int pageSize)
        {
            SetDetails(
                name,
                slug,
                bookSubCategoryId,
                authorId,
                isbn,
                pageSize);
        }

        private void SetDetails(
            string name,
            string slug,
            int bookSubCategoryId,
            int authorId,
            string isbn,
            int pageSize)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Kitap adı boş olamaz.", nameof(name));

            if (string.IsNullOrWhiteSpace(slug))
                throw new ArgumentException("Kitap slug alanı boş olamaz.", nameof(slug));

            if (bookSubCategoryId <= 0)
                throw new ArgumentOutOfRangeException(nameof(bookSubCategoryId), "Kitap alt kategori kimliği 0'dan büyük olmalıdır.");

            if (authorId <= 0)
                throw new ArgumentOutOfRangeException(nameof(authorId), "Kitap yazar kimliği 0'dan büyük olmalıdır.");

            if (string.IsNullOrWhiteSpace(isbn))
                throw new ArgumentException("Kitap ISBN alanı boş olamaz.", nameof(isbn));

            if (pageSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(pageSize), "Kitap sayfa sayısı 0'dan büyük olmalıdır.");

            Name = name.Trim();
            Slug = slug.Trim();
            BookSubCategoryId = bookSubCategoryId;
            AuthorId = authorId;
            ISBN = isbn.Trim();
            PageSize = pageSize;
        }


        public string Name { get; private set; } = string.Empty;
        public string Slug { get; private set; } = string.Empty;
        public int BookSubCategoryId { get; private set; }
        public BookSubCategory BookSubCategory { get; private set; } = null!;
        public int AuthorId { get; set; }
        public Author Author { get; private set; } = null!;
        public string ISBN { get; set; } = string.Empty;
        public int PageSize { get; set; }

        public DateTimeOffset CreatedAtUtc { get; private set; }

        public DateTimeOffset? UpdatedAtUtc { get; private set; }
    }
}
