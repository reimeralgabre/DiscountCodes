using Xunit;
using Discount.Server.Core;

namespace Discount.Tests
{
    public class RandomCodeGeneratorTests
    {
        [Fact]
        public void GeneratesCode_WithCorrectLength()
        {
            var generator = new RandomCodeGenerator();
            var code = generator.GenerateCode(7);
            Assert.Equal(7, code.Length);

            code = generator.GenerateCode(8);
            Assert.Equal(8, code.Length);
        }

        [Fact]
        public void GeneratesCode_IsUnique()
        {
            var generator = new RandomCodeGenerator();
            var code1 = generator.GenerateCode(7);
            var code2 = generator.GenerateCode(7);
            Assert.NotEqual(code1, code2);
        }
    }
}
