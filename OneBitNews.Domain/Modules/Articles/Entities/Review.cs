using OneBitNews.Domain.Modules.Articles.Enum;

namespace OneBitNews.Domain.Modules.Articles.Entities
{
    public class Review : BaseEntity
    {
        public Guid ArticleId { get; private set; }
        public Guid ReviewerId { get; private set; }
        public string Comment { get; private set; } = default!;
        public ReviewDecision Decision { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private Review() { }

        public static Review Create(Guid articleId, Guid reviewerId,
            string comment, ReviewDecision decision)
        {
            return new Review
            {
                Id = Guid.NewGuid(),
                ArticleId = articleId,
                ReviewerId = reviewerId,
                Comment = comment,
                Decision = decision,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
