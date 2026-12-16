using Clivera.Domain.Catalog;

namespace Clivera.Domain.Users
{
    public class User
    {
        public int Id { get; private set; }
        public string Username { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public string FullName { get; private set; } = string.Empty;
        public int RoleId { get; private set; }
        public Role Role { get; private set; } = null!;

        private User() { }

        public User(string username, string passwordHash, string fullName, Role role)
        {
            Username = username;
            PasswordHash = passwordHash;
            FullName = fullName;
            Role = role;
        }
    }
}
