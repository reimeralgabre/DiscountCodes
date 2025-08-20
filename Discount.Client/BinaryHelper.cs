using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Discount.Client
{
    internal static class BinaryHelpers
    {
        public static void WriteUInt16LE(this Stream s, ushort v)
        {
            Span<byte> b = stackalloc byte[2];
            b[0] = (byte)(v & 0xFF);
            b[1] = (byte)((v >> 8) & 0xFF);
            s.Write(b);
        }

        public static void WriteFixedAscii(this Stream s, string value, int len)
        {
            byte[] buf = new byte[len];
            int copy = Math.Min(len, value.Length);
            Encoding.ASCII.GetBytes(value, 0, copy, buf, 0);
            s.Write(buf, 0, len);
        }

        public static byte ReadByteExact(this Stream s)
        {
            int r = s.ReadByte();
            if (r < 0) throw new EndOfStreamException();
            return (byte)r;
        }
    }
}
