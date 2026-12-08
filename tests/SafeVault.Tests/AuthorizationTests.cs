using NUnit.Framework;
using SafeVault.Models;

namespace SafeVault.Tests;

[TestFixture]
public class AuthorizationTests
{
    private readonly SafeVault.Services.AuthorizationService _authz = new();

    [Test]
    public void Admin_CanAccessAdminArea() =>
        Assert.That(_authz.HasAccess(new User { Username = "admin", Role = Roles.Admin }, Roles.Admin), Is.True);

    [Test]
    public void User_CannotAccessAdminArea() =>
        Assert.That(_authz.HasAccess(new User { Username = "john", Role = Roles.User }, Roles.Admin), Is.False);

    [Test]
    public void NullUser_IsDenied() =>
        Assert.That(_authz.HasAccess(null, Roles.Admin), Is.False);
}
