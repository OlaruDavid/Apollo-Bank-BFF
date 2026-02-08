using Apollo.Application.Contracts.Infrastructure;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;

namespace ApolloBank.Infrastructure.Implementations;

public class AesEncryptionService(IConfiguration config) : IAesEncryptionService
{
    private readonly byte[] _key = Convert.FromBase64String(config["Aes:Key"]!);
    private readonly byte[] _iv = Convert.FromBase64String(config["Aes:IV"]!);

    public string Encrypt(string value)
    {
        using Aes aes = Aes.Create();

        aes.Key = _key;
        aes.IV = _iv;

        var encryptor = aes.CreateEncryptor();

        using var ms = new MemoryStream();
        using var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
        using var sw = new StreamWriter(cs);

        sw.Write(value);

        sw.Close();

        return Convert.ToBase64String(ms.ToArray());
    }

    public string Decrypt(string value)
    {
        using Aes aes = Aes.Create();

        aes.Key = _key;
        aes.IV = _iv;

        var decryptor = aes.CreateDecryptor();
        var bytes = Convert.FromBase64String(value);

        using var ms = new MemoryStream(bytes);
        using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
        using var sr = new StreamReader(cs);

        return sr.ReadToEnd();
    }
}
