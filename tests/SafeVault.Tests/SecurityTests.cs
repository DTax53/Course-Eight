using NUnit.Framework;
using SafeVault.Services;

namespace SafeVault.Tests;

[TestFixture]
public class SecurityTests
{
    [Test]
    public void SQLInjection_ShouldBeSanitized()
    {
        var result = InputValidator.SanitizeUsername("admin' OR '1'='1");
        Assert.That(result, Does.Not.Contain("'"));
        Assert.That(result, Does.Not.Contain(" "));
    }

    [Test]
    public void XSS_ShouldBeEncoded()
    {
        var encoded = OutputEncoder.Encode("<script>alert('XSS')</script>");
        Assert.That(encoded, Does.Not.Contain("<script>"));
        Assert.That(encoded, Does.Contain("&lt;script&gt;"));
    }

    [Test]
    public void InvalidEmail_ShouldThrow() =>
        Assert.Throws<ArgumentException>(() => InputValidator.ValidateEmail("not-an-email"));

    [Test]
    public void EmptyUsername_ShouldThrow() =>
        Assert.Throws<ArgumentException>(() => InputValidator.SanitizeUsername("  "));
}
