using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Discount.Server.Infrastructure
{
    public static class BinaryHelpers
    {
        public static ushort ReadUInt16(Stream stream)
        {
            Span<byte> buffer = stackalloc byte[2];
            FillBuffer(stream, buffer);
            return BitConverter.ToUInt16(buffer);
        }

        public static void WriteUInt16(Stream stream, ushort value)
        {
            var bytes = BitConverter.GetBytes(value);
            stream.Write(bytes, 0, 2);
        }

        public static byte ReadByte(Stream stream)
        {
            int b = stream.ReadByte();
            if (b == -1) throw new EndOfStreamException();
            return (byte)b;
        }

        public static void WriteByte(Stream stream, byte value)
        {
            stream.WriteByte(value);
        }

        public static string ReadFixedString(Stream stream, int length)
        {
            var buffer = new byte[length];
            int read = stream.Read(buffer, 0, length);
            if (read < length) throw new EndOfStreamException();
            return Encoding.ASCII.GetString(buffer).TrimEnd('\0');
        }

        public static void WriteFixedString(Stream stream, string value, int length)
        {
            var buffer = new byte[length];
            var strBytes = Encoding.ASCII.GetBytes(value);
            Array.Copy(strBytes, buffer, Math.Min(strBytes.Length, length));
            stream.Write(buffer, 0, length);
        }

        private static void FillBuffer(Stream stream, Span<byte> buffer)
        {
            int read, offset = 0;
            while (offset < buffer.Length &&
                   (read = stream.Read(buffer.Slice(offset))) > 0)
            {
                offset += read;
            }
            if (offset < buffer.Length)
                throw new EndOfStreamException();
        }
    }
}
