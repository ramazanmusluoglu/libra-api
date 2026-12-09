namespace Libra.Domain.Entities
{
    public sealed class BookSubCategory : Entity<int>, IAuditable
    {
        private BookSubCategory()
        {
            // ef core tarafından kullanılacak.
        }

        public BookSubCategory(int bookMainCategoryId, string name, string slug)
        {
            SetDetails(bookMainCategoryId, name, slug);
        }

        public void Update(int bookMainCategoryId, string name, string slug)
        {
            SetDetails(bookMainCategoryId, name, slug);
        }

        private void SetDetails(int bookMainCategoryId, string name, string slug)
        {
            if (bookMainCategoryId <= 0)
                throw new ArgumentOutOfRangeException(nameof(bookMainCategoryId),
                    bookMainCategoryId, "Ana kategori kimliği sıfırdan büyük olmalıdır.");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Alt kategori adı boş olamaz.", nameof(name));

            if (string.IsNullOrWhiteSpace(slug))
                throw new ArgumentException("Slug boş olamaz.", nameof(slug));

            BookMainCategoryId = bookMainCategoryId;
            Name = name.Trim();
            Slug = slug.Trim();
        }


        public int BookMainCategoryId { get; private set; }
        public BookMainCategory BookMainCategory { get; private set; } = null!;
        public string Name { get; private set; } = string.Empty;
        public string Slug { get; private set; } = string.Empty;

        public DateTimeOffset CreatedAtUtc { get; private set; }
        public DateTimeOffset? UpdatedAtUtc { get; private set; }

    }
}
