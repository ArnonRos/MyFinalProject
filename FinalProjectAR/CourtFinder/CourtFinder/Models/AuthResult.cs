namespace Models
{
    // תוצאה של התחברות או הרשמה: האם הצליח, ואם לא אז למה
    public class AuthResult
    {
        public bool IsSuccess { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;

        public User? AuthenticatedUser { get; set; }
    }
}
