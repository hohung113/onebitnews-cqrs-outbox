using OneBitNews.Domain.Modules.Users.Entities;
using OneBitNews.Domain.Modules.Journals.Entities;
using OneBitNews.Domain.Modules.Articles.Enum;

namespace OneBitNews.Persistence;

public static class FakeData
{
    // ✅ Fake User
    public static readonly Guid UserId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public static User GetUser()
    {
        return User.Create(
            "Hung",
            "Ho",
            "hungdev",
            "hashed-password",
            UserRole.Author
        );
    }

    // ✅ Fake Journal
    public static readonly Guid JournalId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public static Journal GetJournal()
    {
        return Journal.Create(
            "Demo Journal",
            "DJ"
        );
    }
}
