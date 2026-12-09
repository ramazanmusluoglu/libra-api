using Libra.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Libra.Infrastructure.Persistence.Configurations
{
    public sealed class BookSubCategoryConfiguration : IEntityTypeConfiguration<BookSubCategory>
    {
        public void Configure(EntityTypeBuilder<BookSubCategory> builder)
        {
            builder.ToTable("BookSubCategories");
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.BookMainCategory)
                .WithMany()
                .HasForeignKey(x => x.BookMainCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.BookMainCategoryId, x.Slug })
                .IsUnique();

            builder.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Slug)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(x => x.BookMainCategoryId)
                .IsRequired();

            builder.Property(x => x.CreatedAtUtc)
                .IsRequired();

            builder.Property(x => x.UpdatedAtUtc);

        }
    }
}
