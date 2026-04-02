using OneBitNews.Domain.Modules.Articles.Enum;

namespace OneBitNews.Domain.Modules.Articles.Entities
{
    public class ArticleStageAudit : BaseEntity
    {
        public Guid ArticleId { get; private set; }
        public ArticleStage Stage { get; private set; }
        public DateTime StartDate { get; private set; }

        private ArticleStageAudit() { }

        public static ArticleStageAudit Create(Guid articleId, ArticleStage stage)
        {
            return new ArticleStageAudit
            {
                Id = Guid.NewGuid(),
                ArticleId = articleId,
                Stage = stage,
                StartDate = DateTime.UtcNow
            };
        }
    }
}
