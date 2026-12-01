using _3var.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using _3var.Commands;

namespace _3var.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly SalaryCalculator _calculator = new SalaryCalculator();

        private string _grossInput = "100000";
        private string _ndflInput = "13";
        private string _errorMessage = "";
        private decimal _tax;
        private decimal _net;

        public MainWindowViewModel()
        {
            Recalculate();   // как раньше: расчёт при запуске
        }

        public string GrossInput
        {
            get => _grossInput;
            set
            {
                if (SetProperty(ref _grossInput, value))
                    Recalculate();   // живой пересчёт, как раньше в TextChanged
            }
        }

        public string NdflInput
        {
            get => _ndflInput;
            set
            {
                if (SetProperty(ref _ndflInput, value))
                    Recalculate();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            private set => SetProperty(ref _errorMessage, value);
        }

        // вычисляемые свойства только для чтения
        public string TaxText => $"НДФЛ: {_tax:N2}";
        public string NetText => $"На руки: {_net:N2}";

        private void Recalculate()
        {
            ErrorMessage = "";

            if (!decimal.TryParse(GrossInput, out decimal gross) || !_calculator.IsGrossValid(gross))
            {
                ErrorMessage = $"Оклад >= {SalaryCalculator.MinGross}";
                return;
            }

            if (!decimal.TryParse(NdflInput, out decimal percent) || !_calculator.IsPercentValid(percent))
            {
                ErrorMessage = $"НДФЛ {SalaryCalculator.MinPercent}..{SalaryCalculator.MaxPercent}";
                return;
            }

            _tax = _calculator.CalculateTax(gross, percent);
            _net = _calculator.CalculateNet(gross, percent);

            OnPropertyChanged(nameof(TaxText));
            OnPropertyChanged(nameof(NetText));
        }
    }
}
