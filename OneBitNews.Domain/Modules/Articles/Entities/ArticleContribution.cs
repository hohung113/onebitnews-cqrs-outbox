using OneBitNews.Domain.Modules.Articles.Enum;

namespace OneBitNews.Domain.Modules.Articles.Entities
{
    public class ArticleContribution : BaseEntity
    {
        public Guid ArticleId { get; private set; }
        public Guid UserId { get; private set; }
        public ContributionArea ContributionAreas { get; private set; }

        private ArticleContribution() { }

        public static ArticleContribution Create(Guid articleId, Guid userId, ContributionArea areas)
        {
            return new ArticleContribution
            {
                Id = Guid.NewGuid(),
                ArticleId = articleId,
                UserId = userId,
                ContributionAreas = areas
            };
        }
    }
}
