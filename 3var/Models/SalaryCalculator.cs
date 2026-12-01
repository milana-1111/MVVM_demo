using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3var.Models
{
    public class SalaryCalculator
    {
        public const decimal MinGross = 0m;
        public const decimal MinPercent = 0m;
        public const decimal MaxPercent = 100m;

        public bool IsGrossValid(decimal gross)
        {
            return gross >= MinGross;
        }

        public bool IsPercentValid(decimal percent)
        {
            return percent >= MinPercent && percent <= MaxPercent;
        }

        public decimal CalculateTax(decimal gross, decimal percent)
        {
            return gross * percent / 100m;
        }

        public decimal CalculateNet(decimal gross, decimal percent)
        {
            return gross - CalculateTax(gross, percent);
        }
    }
}
