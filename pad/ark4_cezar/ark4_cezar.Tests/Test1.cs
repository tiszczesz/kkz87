

using ark4_cezar.Console;

namespace ark4_cezar.Tests
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            FirstToTest ft = new FirstToTest();
            Assert.AreEqual("HELLO", ft.Hello());
            Assert.AreEqual(3.0, ft.Add(1.0, 2.0));
        }
    }
}
