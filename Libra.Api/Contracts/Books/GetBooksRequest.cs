namespace Libra.Api.Contracts.Books
{
    public sealed class GetBooksRequest
    {
        public int PageNumber { get; init; } = 1; // init, property’ye yalnızca nesne oluşturulurken değer vermeyi sağlar.
        public int PageSize { get; init; } = 20;
        public string? Search { get; init; }
        public string Sort { get; init; } = "name";
        public string Direction { get; init; } = "asc";
    }
}
