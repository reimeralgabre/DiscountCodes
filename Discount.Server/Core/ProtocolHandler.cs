using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Discount.Server.Infrastructure;

namespace Discount.Server.Core
{
    public class ProtocolHandler
    {
        private readonly RandomCodeGenerator _generator;
        private readonly CodeStore _store;

        public ProtocolHandler(RandomCodeGenerator generator, CodeStore store)
        {
            _generator = generator;
            _store = store;
        }

        /// Handles one client request based on the OpCode
        public void Handle(Stream stream)
        {
            byte opCode = BinaryHelpers.ReadByte(stream);

            switch (opCode)
            {
                case 0x01:
                    HandleGenerate(stream);
                    break;

                case 0x02:
                    HandleUseCode(stream);
                    break;

                default:
                    BinaryHelpers.WriteByte(stream, 4);
                    break;
            }
        }

        private void HandleGenerate(Stream stream)
        {
            ushort count = BinaryHelpers.ReadUInt16(stream);
            byte length = BinaryHelpers.ReadByte(stream);

            //Handle error
            if (count > 2000 || (length != 7 && length != 8))
            {
                BinaryHelpers.WriteByte(stream, 4);
                return;
            }

            var codes = _generator.GenerateCodes(count, length);
            bool added = _store.AddCodes(codes);

            BinaryHelpers.WriteByte(stream, added ? (byte)1 : (byte)0);
        }

        private void HandleUseCode(Stream stream)
        {
            string code = BinaryHelpers.ReadFixedString(stream, 8);

            byte result = _store.UseCode(code);

            BinaryHelpers.WriteByte(stream, result);
        }
    }
}
