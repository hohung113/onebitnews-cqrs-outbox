using OneBitNews.Domain.Modules.Articles.Enum;

namespace OneBitNews.Domain.Modules.Users.Entities
{
    public class User : BaseEntity
    {
        public string FirstName { get; private set; } = default!;
        public string LastName { get; private set; } = default!;
        public string FullName => $"{FirstName} {LastName}";
        public string Username { get; private set; } = default!;
        public string PasswordHash { get; private set; } = default!;
        public UserRole Role { get; private set; }

        private User() { }

        public static User Create(string firstName, string lastName,
            string username, string passwordHash, UserRole role)
        {
            return new User
            {
                Id = Guid.NewGuid(),
                FirstName = firstName,
                LastName = lastName,
                Username = username,
                PasswordHash = passwordHash,
                Role = role
            };
        }

        public void ChangePassword(string newHash) => PasswordHash = newHash;
    }
}
