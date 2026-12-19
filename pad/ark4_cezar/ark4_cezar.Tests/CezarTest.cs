using ark4_cezar.Console;

namespace ark4_cezar.Tests;

[TestClass]
public class CezarTest
{
    [TestMethod]
    public void If_abc_Key_3_Returns_def()
    {
        Cezar cezar = new Cezar();
        string result = cezar.Encrypt("abc",3);
        Assert.AreEqual("def", result);
    }
    [TestMethod]
    public void If_abc_Key_0_Returns_abc()
    {
        Cezar cezar = new Cezar();
        string result = cezar.Encrypt("abc", 0);
        Assert.AreEqual("abc", result);
    }
}
