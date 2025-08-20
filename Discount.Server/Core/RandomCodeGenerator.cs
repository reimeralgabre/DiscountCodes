using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discount.Server.Core
{
    public class RandomCodeGenerator
    {
        private static readonly char[] _chars =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789".ToCharArray();

        private readonly Random _random = new Random();

        //Generates unique discount codes
        public IEnumerable<string> GenerateCodes(int count, int length)
        {
            if (length < 7 || length > 8)
                throw new ArgumentException("Code length must be 7 or 8 characters.");

            var codes = new HashSet<string>();

            while (codes.Count < count)
            {
                var code = GenerateCode(length);
                codes.Add(code);
            }

            return codes;
        }

        public string GenerateCode(int length)
        {
            var buffer = new char[length];
            for (int i = 0; i < length; i++)
            {
                buffer[i] = _chars[_random.Next(_chars.Length)];
            }
            return new string(buffer);
        }
    }
}
