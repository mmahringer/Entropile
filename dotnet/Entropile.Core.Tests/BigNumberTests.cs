using Entropile.Services.Format;
using Xunit;

namespace Entropile.Core.Tests
{
    /// <summary>Ridiculous numbers (docs/UX_Gameplay_Improvements.md, step 3): names up to the centillion.</summary>
    public class BigNumberTests
    {
        [Fact]
        public void Illions_are_named_up_to_the_centillion()
        {
            Assert.Equal("thousand", NumberFormatter.IllionName(1));
            Assert.Equal("decillion", NumberFormatter.IllionName(11));
            Assert.Equal("undecillion", NumberFormatter.IllionName(12));
            Assert.Equal("vigintillion", NumberFormatter.IllionName(21));
            Assert.Equal("trigintillion", NumberFormatter.IllionName(31));          // 10^93
            Assert.Equal("quadragintillion", NumberFormatter.IllionName(41));       // 10^123
            Assert.Equal("novemnonagintillion", NumberFormatter.IllionName(100));
            Assert.Equal("centillion", NumberFormatter.IllionName(101));            // 10^303
            Assert.Null(NumberFormatter.IllionName(102));
        }

        [Fact]
        public void Huge_numbers_count_visibly()
        {
            Assert.Equal("0", NumberFormatter.Huge(-1));
            Assert.Equal("316", NumberFormatter.Huge(2.5));
            Assert.Equal("4.27 trigintillion", NumberFormatter.Huge(93 + System.Math.Log10(4.27)));
            Assert.Equal("42.7 trigintillion", NumberFormatter.Huge(94 + System.Math.Log10(4.27)));
            Assert.Equal("427 trigintillion", NumberFormatter.Huge(95 + System.Math.Log10(4.27)));
            Assert.Equal("1.00e350", NumberFormatter.Huge(350));
            Assert.Equal("1.2 trigintillion", NumberFormatter.Order(93.08, Notation.Named));   // the Named setting reaches further too
        }
    }
}
