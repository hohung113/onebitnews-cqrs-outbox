using OneBitNews.Domain.Modules.Articles.Enum;

namespace OneBitNews.Domain.Modules.Articles.Entities
{
    public class ArticleParticipant : BaseEntity
    {
        public Guid ArticleId { get; private set; }
        public Guid UserId { get; private set; }
        public ParticipantRole Role { get; private set; }

        private ArticleParticipant() { }

        public static ArticleParticipant Create(Guid userId, Guid articleId, ParticipantRole role)
        {
            return new ArticleParticipant
            {
                Id = Guid.NewGuid(),
                ArticleId = articleId,
                UserId = userId,
                Role = role
            };
        }
    }
}
