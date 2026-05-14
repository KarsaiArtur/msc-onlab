using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;

public static class PartyCodeUtility
{
    static readonly byte[] Key =
    {
        91, 23, 177, 44,
        12, 99, 201, 5
    };

    public static string Encode(string ip)
    {
        byte[] ipBytes = IPAddress.Parse(ip).GetAddressBytes();

        byte[] random = new byte[4];
        RandomNumberGenerator.Fill(random);

        byte[] data = new byte[8];

        Array.Copy(random, 0, data, 0, 4);
        Array.Copy(ipBytes, 0, data, 4, 4);

        for (int i = 0; i < data.Length; i++)
            data[i] ^= Key[i];

        return Convert.ToBase64String(data)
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

        byte[] data = Convert.FromBase64String(code);

        for (int i = 0; i < data.Length; i++)
            data[i] ^= Key[i];

        byte[] ipBytes = data.Skip(4).Take(4).ToArray();

        return string.Join(".", ipBytes.Select(b => b.ToString()));
    }
}