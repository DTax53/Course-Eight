# SafeVault

A secure ASP.NET Core (.NET 8) training project demonstrating core application-security practices.

## Security Features
- SQL injection protection via parameterized queries
- Password hashing with BCrypt
- Cookie authentication (HttpOnly, Secure, SameSite=Strict)
- Role-based authorization (Admin / User)
- Input validation for usernames and emails
- XSS protection via output encoding, CSP and security headers
- CSRF protection via anti-forgery tokens on POST actions
- Automated NUnit security tests

## Project Structure
```
SafeVault/
├── SafeVault.sln
├── src/SafeVault/          Controllers, Models, Services, Data, Views, Program.cs
├── tests/SafeVault.Tests/  SecurityTests, AuthenticationTests, AuthorizationTests
├── database/schema.sql
├── .gitignore
├── README.md
└── LICENSE
```

## Getting Started
1. Create the database: `mysql -u root -p < database/schema.sql`
2. Set the connection string with user secrets (never commit real credentials):
   ```
   cd src/SafeVault
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "server=localhost;database=SafeVault;uid=safevault_app;pwd=YOUR_PASSWORD"
   ```
3. Run: `dotnet run --project src/SafeVault`
4. Test: `dotnet test`

In production use environment variables or Azure Key Vault for secrets.

## Possible Enhancements
JWT auth, ASP.NET Core Identity, MFA, account lockout, Serilog, Azure Key Vault, Docker, GitHub Actions CI/CD, OWASP Dependency-Check, SonarQube.

## Git
```
git init
git add .
git commit -m "Initial SafeVault secure implementation"
git branch -M main
git remote add origin https://github.com/yourusername/SafeVault.git
git push -u origin main
```
