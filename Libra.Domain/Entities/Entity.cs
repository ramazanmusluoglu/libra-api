namespace Libra.Domain.Entities
{
    public abstract class Entity<Tid> where Tid : notnull //Tid int, long veya guid olabilsin diye direkt bir tip ataması yapmadım. Tid boş olamaz.
    {
        public Tid Id { get; protected set; } = default!; // Id yi dışarıdan bir kod değiştiremez; entity ve ondan türeyen sınıflar değiştirebilir. default! başlangıç değerinin daha sonra constructor veya ef core tarafından verileceğini söyler.
    }
}
