using System;
using System.Security.Cryptography;

public static class MongoIdGenerator
{
    private static readonly byte[] MachineAndProcess = GenerateMachineAndProcess();
    private static int _increment = RandomNumberGenerator.GetInt32(0, 0xFFFFFF);

    public static string Generate()
    {
        byte[] bytes = new byte[12];

        // 4 byte timestamp (seconds since Unix epoch)
        int timestamp = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        bytes[0] = (byte)(timestamp >> 24);
        bytes[1] = (byte)(timestamp >> 16);
        bytes[2] = (byte)(timestamp >> 8);
        bytes[3] = (byte)(timestamp);

        // 5 byte machine + process
        Buffer.BlockCopy(MachineAndProcess, 0, bytes, 4, 5);

        // 3 byte increment
        int inc = System.Threading.Interlocked.Increment(ref _increment) & 0xFFFFFF;
        bytes[9]  = (byte)(inc >> 16);
        bytes[10] = (byte)(inc >> 8);
        bytes[11] = (byte)(inc);

        return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
    }

    private static byte[] GenerateMachineAndProcess()
    {
        byte[] bytes = new byte[5];
        RandomNumberGenerator.Fill(bytes);
        return bytes;
    }
}