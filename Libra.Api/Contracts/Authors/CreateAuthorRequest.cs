namespace Libra.Api.Contracts.Authors
{
    /// <summary>Yeni yazar oluşturmak için gönderilen bilgiler.</summary>
    /// <example>{"name":"Oğuz","surname":"Atay","slug":"oguz-atay","biography":"1934 yılında doğmuştur."}</example>
    public sealed record CreateAuthorRequest(
        string Name,
        string Surname,
        string Slug,
        string Biography);
}
