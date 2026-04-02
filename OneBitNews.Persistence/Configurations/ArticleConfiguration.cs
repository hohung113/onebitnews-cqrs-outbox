using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OneBitNews.Domain.Modules.Articles.Entities;

namespace OneBitNews.Persistence.Configurations
{
    public class ArticleConfiguration : IEntityTypeConfiguration<Article>
    {
        public void Configure(EntityTypeBuilder<Article> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title).IsRequired();
            builder.Property(x => x.Scope);
            builder.Property(x => x.CurrentStage);

            builder.Ignore(x => x.DomainEvents);

        }
    }
}
