using Libra.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Libra.Infrastructure.Persistence.Configurations
{
    public sealed class BookMainCategoryConfiguration : IEntityTypeConfiguration<BookMainCategory>
    {
        public void Configure(EntityTypeBuilder<BookMainCategory> builder)
        {
            builder.ToTable("BookMainCategories");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Slug)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(x => x.CreatedAtUtc)
                .IsRequired();

            builder.Property(x => x.UpdatedAtUtc);

        }
    }
}
