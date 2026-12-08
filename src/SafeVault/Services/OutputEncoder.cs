using System.Net;

namespace SafeVault.Services;

public static class OutputEncoder
{
    public static string Encode(string input) => WebUtility.HtmlEncode(input);
}
