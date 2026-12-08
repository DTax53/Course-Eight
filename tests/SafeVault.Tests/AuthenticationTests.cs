using NUnit.Framework;
using SafeVault.Services;

namespace SafeVault.Tests;

[TestFixture]
public class AuthenticationTests
{
    private readonly AuthenticationService _auth = new();

    [Test]
    public void ValidPassword_ShouldAuthenticate()
    {
        var hash = _auth.HashPassword("SecurePassword123!");
        Assert.That(_auth.VerifyPassword("SecurePassword123!", hash), Is.True);
    }

    [Test]
    public void WrongPassword_ShouldFail()
    {
        var hash = _auth.HashPassword("CorrectPassword");
        Assert.That(_auth.VerifyPassword("WrongPassword", hash), Is.False);
    }
}
