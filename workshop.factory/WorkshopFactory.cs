using System.Reflection.Metadata.Ecma335;
using workshop.models;

namespace workshop.factory;

public class WorkshopFactory
{
    public Calculation GetCalculation(int a, int b, int result)
    {
        return new Calculation()
        {
            a = a,
            b = b,
            result = result
        };
    }
}
