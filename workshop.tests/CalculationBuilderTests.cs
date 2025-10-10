using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using workshop.builders;
using workshop.calculator;

namespace workshop.tests
{
    public class CalculationBuilderTests
    {
        [Test]
        public void CalculationBuilderTest()
        {
            ICalculationBuilder calculationBuilder = new CalculationBuilder();
            
            int a = 1;
            int b = 1;
            int result = 2;
            var calculation = calculationBuilder.SetA(a).SetB(b).SetResult(result).Build();
                        
            Assert.That(calculation.a, Is.EqualTo(a));
            Assert.That(calculation.b, Is.EqualTo(b));
            Assert.That(calculation.result, Is.EqualTo(result));
            Assert.That(calculation.CreationDate.Day, Is.EqualTo(DateTime.Now.Day));
            Assert.That(calculation.CreationDate.Month, Is.EqualTo(DateTime.Now.Month));
            Assert.That(calculation.CreationDate.Year, Is.EqualTo(DateTime.Now.Year));

        }
    }
}
