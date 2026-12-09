namespace Libra.Domain.Entities
{
    public sealed class BookMainCategory : Entity<int>, IAuditable
    {
        private BookMainCategory()
        {
            // ef core tarafından kullanılacak.
        }

        public BookMainCategory(string name, string slug)
        {
            SetDetails(name, slug);
        }

        public void Update(string name, string slug)
        {
            SetDetails(name, slug);
        }

        private void SetDetails(string name, string slug)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Ana kategori adı boş olamaz.", nameof(name));
            }

            if (string.IsNullOrWhiteSpace(slug))
            {
                throw new ArgumentException("Slug boş olamaz.", nameof(slug));
            }

            Name = name.Trim();
            Slug = slug.Trim();
        }


        public string Name { get; private set; } = string.Empty; // string.Empty = name in başlangıç değerini boş metin yapar / private set= sadece parametre ile değer almasına izin verir. yani mesela Name="Roman" yaparsan derleyici hata verir.
        public string Slug { get; private set; } = string.Empty;

        public DateTimeOffset CreatedAtUtc { get; private set; }
        public DateTimeOffset? UpdatedAtUtc { get; private set; }
    }
}
