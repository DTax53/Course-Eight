using SafeVault.Models;

namespace SafeVault.Services;

public class AuthorizationService
{
    public bool HasAccess(User user, string requiredRole)
    {
        if (user == null) return false;
        return string.Equals(user.Role, requiredRole, StringComparison.OrdinalIgnoreCase);
    }
}
