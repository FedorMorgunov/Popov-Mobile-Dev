using System.Collections.ObjectModel;

namespace Lab2_6_MAUI
{
    public class User
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public IEnumerable<string> TopFollowers { get; set; } = Array.Empty<string>();
        public IEnumerable<string> FavoriteTech { get; set; } = Array.Empty<string>();
    }
}
