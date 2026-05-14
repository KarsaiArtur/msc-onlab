using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public static class PartyCodeUtility
{
    static readonly byte[] Key =
        Encoding.UTF8.GetBytes("12345678901234567890123456789012");

    public static string Encode(string ip)
    {
        using Aes aes = Aes.Create();

        aes.Key = Key;
        aes.GenerateIV();

        using var ms = new MemoryStream();

        ms.Write(aes.IV, 0, aes.IV.Length);

        using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
        {
            byte[] data = Encoding.UTF8.GetBytes(ip);
            cs.Write(data, 0, data.Length);
        }

        return Convert.ToBase64String(ms.ToArray())
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    public static string Decode(string code)
    {
        code = code
            .Replace('-', '+')
            .Replace('_', '/');

        while (code.Length % 4 != 0)
            code += "=";

        byte[] full = Convert.FromBase64String(code);

        using Aes aes = Aes.Create();

        aes.Key = Key;

        byte[] iv = new byte[16];
        Array.Copy(full, 0, iv, 0, 16);

        aes.IV = iv;

        using var ms = new MemoryStream(full, 16, full.Length - 16);
        using var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
        using var sr = new StreamReader(cs);

        return sr.ReadToEnd();
    }
}