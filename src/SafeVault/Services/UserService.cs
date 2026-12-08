using SafeVault.Data;
using SafeVault.Models;

namespace SafeVault.Services;

public class UserService
{
    private readonly IUserRepository _repository;
    private readonly AuthenticationService _auth;

    public UserService(IUserRepository repository, AuthenticationService auth)
    {
        _repository = repository;
        _auth = auth;
    }

    public void CreateUser(string username, string email, string password)
    {
        username = InputValidator.SanitizeUsername(username);
        email = InputValidator.ValidateEmail(email);

        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            throw new ArgumentException("Password must be at least 8 characters.");

        _repository.Create(new User
        {
            Username = username,
            Email = email,
            PasswordHash = _auth.HashPassword(password),
            Role = Roles.User
        });
    }

    public User Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            return null;

        var user = _repository.GetByUsername(InputValidator.SanitizeUsername(username));
        if (user == null) return null;

        return _auth.VerifyPassword(password, user.PasswordHash) ? user : null;
    }
}
