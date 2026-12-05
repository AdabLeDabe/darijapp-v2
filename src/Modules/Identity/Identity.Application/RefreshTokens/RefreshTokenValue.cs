using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace Identity.Application.RefreshTokens;

public static class RefreshTokenValue
{
    public static string New() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(64));

    public static string Hash(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}