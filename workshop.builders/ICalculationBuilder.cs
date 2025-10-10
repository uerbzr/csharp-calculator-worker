using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using workshop.models;

namespace workshop.builders
{
    public interface ICalculationBuilder
    {
        ICalculationBuilder SetA(int a);
        ICalculationBuilder SetB(int b);
        ICalculationBuilder SetResult(int result);      
        Calculation Build();
    }
}
