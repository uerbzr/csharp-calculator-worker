using workshop.models;

namespace workshop.builders;

public class CalculationBuilder : ICalculationBuilder
{
    private Calculation _calculation = new();

    public ICalculationBuilder SetA(int a)
    {
        _calculation.a = a;
        return this;
    }
    public ICalculationBuilder SetB(int b)
    {
        _calculation.b = b;
        return this;
    }
    public ICalculationBuilder SetResult(int result)
    {
        _calculation.result = result;
        return this;
    }
    public Calculation Build()
    {
        return _calculation;
    }
}
