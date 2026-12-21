using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Pizza.TestTools;

namespace Pizza.TestTools
{
    [TestClass]
    public class ExtendedAssetsTest
    {

        [TestMethod]
        public void String1_and_string2_equal()
        {
            string string1 =@"{""a"":1}";
            string string2 =@"{""a"":1}";

            JsonAsserts.JsonsBeEquivalent(string1, string2);
        }

        [TestMethod]
        public void String1_and_string2_notEqual_shouldThrow()
        {
            string string1 =@"{""a"":1}";
            string string2 =@"{""a"":2}";

            string expectedErrorMessage = "Assert.Fail failed. JSONs are different. Differences {\r\n"+
            "  \"a\": [\r\n" +
            "    2,\r\n" +
            "    1\r\n" +
            "  ]\r\n"+
            "}";

            AssertFailedException ex = Assert.ThrowsException<AssertFailedException>(
            () => JsonAsserts.JsonsBeEquivalent(string1, string2));

            // if this test errors but looks fine
            // add a break point and look for \r\n vs \n differences
            // when it prints the error it will normalise it to the line endings expected on OS
            // A really annoying pull your hair out moment.
            Assert.AreEqual(expectedErrorMessage, ex.Message,  ignoreCase: true);
        }

    }
}
