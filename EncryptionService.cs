using System;
using System.IO;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using Microsoft.Extensions.Options;

public class EncryptionService
{
    private readonly byte[] _key;
    private readonly byte[] _iv;

    public EncryptionService(IConfiguration config)
    {
        _iv = Convert.FromBase64String(config["Encryption:IV"]);
        _key = Convert.FromBase64String(config["Encryption:Key"]);
    }

    public void EncryptFile(string inputPath, string outputPath)
    {
        using (var aes = System.Security.Cryptography.Aes.Create())
        using (var encryptor = aes.CreateEncryptor(_key, _iv))
        using (var inputStream = new FileStream(inputPath, FileMode.Open))
        using (var outputStream = new FileStream(outputPath, FileMode.Create))
        using (var cryptoStream = new CryptoStream(outputStream, encryptor, CryptoStreamMode.Write))
        {
            inputStream.CopyTo(cryptoStream);
        }
    }

    public void DecryptFile(string inputPath, string outputPath)
    {
        using (var aes = System.Security.Cryptography.Aes.Create())
        using (var decryptor = aes.CreateDecryptor(_key, _iv))
        using (var inputStream = new FileStream(inputPath, FileMode.Open))
        using (var outputStream = new FileStream(outputPath, FileMode.Create))
        using (var cryptoStream = new CryptoStream(inputStream, decryptor, CryptoStreamMode.Read))
        {
            inputStream.CopyTo(outputStream);
        }
    }
}
