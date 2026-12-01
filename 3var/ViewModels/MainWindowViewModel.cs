using _3var.Commands;
using _3var.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;

namespace _3var.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private const string DefaultGross = "100000";
        private const string DefaultNdfl = "13";

        private readonly SalaryCalculator _calculator = new SalaryCalculator();

        private string _grossInput = DefaultGross;
        private string _ndflInput = DefaultNdfl;
        private string _errorMessage = "";
        private decimal _tax;
        private decimal _net;

        public MainWindowViewModel()
        {
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => Net > 0);
        }

        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public string GrossInput
        {
            get => _grossInput;
            set => SetProperty(ref _grossInput, value);   // без пересчёта
        }

        public string NdflInput
        {
            get => _ndflInput;
            set => SetProperty(ref _ndflInput, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            private set => SetProperty(ref _errorMessage, value);
        }

        public decimal Tax
        {
            get => _tax;
            private set
            {
                if (SetProperty(ref _tax, value))
                    OnPropertyChanged(nameof(TaxText));
            }
        }

        public decimal Net
        {
            get => _net;
            private set
            {
                if (SetProperty(ref _net, value))
                {
                    OnPropertyChanged(nameof(NetText));
                    CopyCommand.RaiseCanExecuteChanged();   // кнопка "Скопировать" перепроверяется
                }
            }
        }

        // вычисляемые свойства только для чтения
        public string TaxText => $"НДФЛ: {_tax:N2}";
        public string NetText => $"На руки: {_net:N2}";

        private void Calculate()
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

            Tax = _calculator.CalculateTax(gross, percent);
            Net = _calculator.CalculateNet(gross, percent);
        }

        private void Reset()
        {
            GrossInput = DefaultGross;
            NdflInput = DefaultNdfl;
            ErrorMessage = "";
            Tax = 0m;
            Net = 0m;
        }

        private void Copy()
        {
            try
            {
                Clipboard.SetText(Net.ToString("N2"));
            }
            catch (System.Runtime.InteropServices.COMException)
            {
                // буфер обмена занят другой программой - не падаем
            }
        }
    }
}

