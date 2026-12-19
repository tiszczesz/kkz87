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
    [TestMethod]
    public void If_xyz_Key_3_Returns_abc()
    {
        Cezar cezar = new Cezar();
        string result = cezar.Encrypt("xyz", 3);
        Assert.AreEqual("abc", result);
    }
    [TestMethod]
    public void If_def_Key_Minus_3_Returns_abc()
    {
        Cezar cezar = new Cezar();
        string result = cezar.Encrypt("def", -3);
        Assert.AreEqual("abc", result);
    }
    [TestMethod]
    public void If_abc_Key_29_Returns_def()
    {
        Cezar cezar = new Cezar();
        string result = cezar.Encrypt("abc", 29+26);
        Assert.AreEqual("def", result);
    }
    [TestMethod]
    public void If_ab_SPACE_cd_Key_2_Returns_de_SPACE_fgh()
    {
        Cezar cezar = new Cezar();
        string result = cezar.Encrypt("ab cd", 2);
        Assert.AreEqual("cd ef", result);
    }
}
