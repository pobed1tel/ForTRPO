using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestingApp.ResultCalculationModule
{
    public class Calculation
    {
        private int Counter = 0;
        private int Rightanswers = 0;
        const int MarkRange = 20;

        public void IncreaseCounter() 
        {
            Counter++;
        }
        public void IncreaseRightanswers()
        {
            Rightanswers++;
        }

        public Dictionary<string, double> CalculateResult()
        {
            double percentage = Rightanswers / (double)Counter * 100;
            int mark = (int)Math.Ceiling(percentage / MarkRange);

            Dictionary<string, double> result = new Dictionary<string, double>() {
                {"mark",  mark},
                {"percentage", percentage}
            };
            return result;
        }
    }
}
