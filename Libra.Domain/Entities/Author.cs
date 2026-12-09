namespace Libra.Domain.Entities
{
    public sealed class Author : Entity<int>, IAuditable
    {
        private Author()
        {
            // ef core tarafından kullanılacak.
        }

        public Author(string name, string surname, string slug, string biography)
        {
            SetDetails(name, surname, slug, biography);
        }

        public void Update(
            string name,
            string surname,
            string slug,
            string biography)
        {
            SetDetails(
                name,
                surname,
                slug,
                biography);
        }

        private void SetDetails(string name, string surname, string slug, string biography)
        {
            if (string.IsNullOrWhiteSpace(name)) // isnullorempty boışlukları da kabul eder; isnullorwhitespace ise boşlukları kabul etmez.
            {
                throw new ArgumentException("Yazar adı boş olamaz.", nameof(name));
            }

            if (string.IsNullOrWhiteSpace(surname))
            {
                throw new ArgumentException("Yazar soyadı boş olamaz.", nameof(surname));
            }

            if (string.IsNullOrWhiteSpace(slug))
            {
                throw new ArgumentException("Slug boş olamaz.", nameof(slug));
            }

            if (string.IsNullOrWhiteSpace(biography))
            {
                throw new ArgumentException("Yazar biyografisi boş olamaz.", nameof(biography));
            }

            Name = name.Trim();
            Surname = surname.Trim();
            Slug = slug.Trim().ToLowerInvariant();
            Biography = biography;

        }


        public string Name { get; private set; } = string.Empty;
        public string Surname { get; private set; } = string.Empty;
        public string Slug { get; private set; } = string.Empty;
        public string Biography { get; private set; } = string.Empty;
        public DateTimeOffset CreatedAtUtc { get; private set; }
        public DateTimeOffset? UpdatedAtUtc { get; private set; }
    }
}
