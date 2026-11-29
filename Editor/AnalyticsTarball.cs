using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

public static class AnalyticsTarball
{
    private const int BlockSize = 512;

    public static List<string> ExtractMissing(string tarballPath, Func<string, bool> fileExists)
    {
        List<string> written = new List<string>();
        using FileStream file = File.OpenRead(tarballPath);
        using GZipStream gzip = new GZipStream(file, CompressionMode.Decompress);
        byte[] header = new byte[BlockSize];
        string longName = null;

        while (ReadFully(gzip, header))
        {
            if (IsEmpty(header))
                break;

            char type = (char) header[156];
            long size = ReadOctal(header, 124, 12);
            byte[] data = ReadData(gzip, size);

            if (type == 'L')
            {
                longName = Encoding.UTF8.GetString(data).TrimEnd('\0');
                continue;
            }

            if (type == 'x')
            {
                longName = ReadPaxPath(data) ?? longName;
                continue;
            }

            string name = longName ?? ReadName(header);
            longName = null;
            if (type != '0' && type != '\0')
                continue;

            string target = AnalyticsManifestEditor.GetFolderTargetPath(name, fileExists);
            if (target == null)
                continue;

            Directory.CreateDirectory(Path.GetDirectoryName(target));
            File.WriteAllBytes(target, data);
            written.Add(target);
        }

        return written;
    }

    private static byte[] ReadData(Stream stream, long size)
    {
        byte[] data = new byte[size];
        if (!ReadFully(stream, data))
            throw new EndOfStreamException();

        long padding = (BlockSize - size % BlockSize) % BlockSize;
        if (padding > 0 && !ReadFully(stream, new byte[padding]))
            throw new EndOfStreamException();

        return data;
    }

    private static string ReadName(byte[] header)
    {
        string name = ReadString(header, 0, 100);
        string prefix = ReadString(header, 345, 155);
        return string.IsNullOrEmpty(prefix) ? name : prefix + "/" + name;
    }

    private static string ReadPaxPath(byte[] data)
    {
        foreach (string line in Encoding.UTF8.GetString(data).Split('\n'))
        {
            int key = line.IndexOf(" path=", StringComparison.Ordinal);
            if (key >= 0)
                return line.Substring(key + 6);
        }

        return null;
    }

    private static string ReadString(byte[] header, int offset, int length)
    {
        int end = Array.IndexOf(header, (byte) 0, offset, length);
        return Encoding.UTF8.GetString(header, offset, (end < 0 ? offset + length : end) - offset);
    }

    private static long ReadOctal(byte[] header, int offset, int length)
    {
        string text = ReadString(header, offset, length).Trim();
        return string.IsNullOrEmpty(text) ? 0 : Convert.ToInt64(text, 8);
    }

    private static bool IsEmpty(byte[] header)
    {
        foreach (byte value in header)
        {
            if (value != 0)
                return false;
        }

        return true;
    }

    private static bool ReadFully(Stream stream, byte[] buffer)
    {
        int read = 0;
        while (read < buffer.Length)
        {
            int count = stream.Read(buffer, read, buffer.Length - read);
            if (count == 0)
                return false;
            read += count;
        }

        return true;
    }
}
