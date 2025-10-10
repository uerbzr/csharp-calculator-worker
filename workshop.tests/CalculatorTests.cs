using workshop.calculator;

namespace workshop.tests;

public class CalculatorTests
{
    

    [Test]
    public void OneAddOneEqualsTwo()
    {
        int a = 1;
        int b = 1;
        int expectedResult = 2;
        Calculator calculator = new Calculator();
        int actualResult = calculator.Add(a, b);
        Assert.That(expectedResult, Is.EqualTo(actualResult));
    }
    
}
