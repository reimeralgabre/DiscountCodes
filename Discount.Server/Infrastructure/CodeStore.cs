using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Discount.Server.Infrastructure
{
    public class CodeStore
    {
        private readonly string _codesFile;
        private readonly string _usedFile;
        private readonly HashSet<string> _codes = new();
        private readonly HashSet<string> _usedCodes = new();

        private readonly object _lock = new();

        public CodeStore(string storagePath = "data")
        {
            Directory.CreateDirectory(storagePath);

            _codesFile = Path.Combine(storagePath, "codes.txt");
            _usedFile = Path.Combine(storagePath, "used.txt");

            Load();
        }

        private void Load()
        {
            if (File.Exists(_codesFile))
                foreach (var line in File.ReadAllLines(_codesFile))
                    _codes.Add(line.Trim());

            if (File.Exists(_usedFile))
                foreach (var line in File.ReadAllLines(_usedFile))
                    _usedCodes.Add(line.Trim());
        }

        public bool AddCodes(IEnumerable<string> codes)
        {
            lock (_lock)
            {
                var newOnes = codes.Where(c => !_codes.Contains(c)).ToList();

                if (newOnes.Count == 0)
                    return false;

                foreach (var code in newOnes)
                    _codes.Add(code);

                File.AppendAllLines(_codesFile, newOnes);

                return true;
            }
        }

        public byte UseCode(string code)
        {
            lock (_lock)
            {
                if (string.IsNullOrWhiteSpace(code) || (code.Length != 7 && code.Length != 8))
                    return 3;

                if (!_codes.Contains(code))
                    return 1;

                if (_usedCodes.Contains(code))
                    return 2;

                _usedCodes.Add(code);
                File.AppendAllLines(_usedFile, new[] { code });

                return 0;
            }
        }
    }
}
