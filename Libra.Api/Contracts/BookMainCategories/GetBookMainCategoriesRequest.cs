namespace Libra.Api.Contracts.BookMainCategories
{
    /// <summary>Ana kategori listeleme seçenekleri.</summary>
    public sealed class GetBookMainCategoriesRequest
    {
        /// <summary>Getirilecek sayfanın numarası. En az 1 olmalıdır.</summary>
        /// <example>1</example>
        public int PageNumber { get; init; } = 1;

        /// <summary>Bir sayfada bulunacak kayıt sayısı. 1 ile 100 arasında olmalıdır.</summary>
        /// <example>20</example>
        public int PageSize { get; init; } = 20;

        /// <summary>Kategori adı veya slug içerisinde aranacak metin.</summary>
        /// <example>roman</example>
        public string? Search { get; init; }

        /// <summary>Sıralama alanı. Kabul edilen değerler: name, id.</summary>
        /// <example>name</example>
        public string Sort { get; init; } = "name";

        /// <summary>Sıralama yönü. Kabul edilen değerler: asc, desc.</summary>
        /// <example>asc</example>
        public string Direction { get; init; } = "asc";
    }
}
