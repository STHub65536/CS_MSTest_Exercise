using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TargetProject.Practice;

namespace TestProject.Practice;
[TestClass]
public class CalculatorTests
{
    private static TestContext? textContext;

    [ClassInitialize]
    public static void ClassSetUp(TestContext _context)
    {
        textContext = _context;

        Console.WriteLine("テスト開始");
    } 
    private Calculator? calculator;

    [TestInitialize]
    public void SetUp()
    {
        calculator = new Calculator();
    }

    [DataTestMethod]
    [DataRow(1   , 3   , 4   , DisplayName ="テストケース1:両方に値がある場合")]
    [DataRow(null, 2   , null, DisplayName ="テストケース2:引数xがnullの場合")]
    [DataRow(1   , null, null, DisplayName ="テストケース3:引数yがnullの場合")]
    [DataRow(null, null, null, DisplayName ="テストケース4:両方の引数がnullの場合")]
    public void Add_ReturnsExpectedResult(int? x, int? y, int? expected)
    {
        int? result = calculator.Add(x,y);

        Assert.AreEqual(expected, result);
    }

}