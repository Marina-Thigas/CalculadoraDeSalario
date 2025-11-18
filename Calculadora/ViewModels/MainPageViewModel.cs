using System.ComponentModel;
using System.Windows.Input;
using Calculadora.Models;


namespace Calculadora.ViewModels
{
    public class MainPageViewModel : INotifyPropertyChanged
    {
        private double horasSemanais;
        private double valorHora;
        private string resultado = string.Empty;

        public double HorasSemanais
        {
            get => horasSemanais;
            set { horasSemanais = value; OnPropertyChanged(nameof(HorasSemanais)); }
        }

        public double ValorHora
        {
            get => valorHora;
            set { valorHora = value; OnPropertyChanged(nameof(ValorHora)); }
        }

        public string Resultado
        {
            get => resultado;
            set { resultado = value; OnPropertyChanged(nameof(Resultado)); }
        }

        public ICommand CalcularCommand { get; }

        public MainPageViewModel()
        {
            CalcularCommand = new Command(CalcularSalario);
        }
        private void CalcularSalario()
        {
            if (HorasSemanais <= 0 || ValorHora <= 0)
            {
                Resultado = "Informe valores válidos para horas e valor por hora.";
                return;
            }

            var salario = new SalarioModel();

            // Calcula semanas médias no mês
            double semanasPorMes = 4.333;
            double horasNoMes = HorasSemanais * semanasPorMes;

            // Salário Bruto Mensal
            salario.SalarioBruto = horasNoMes * ValorHora;

            // DSR (descanso semanal remunerado) = 1/6 do salário bruto (se 6 dias semanais)
            salario.DSR = salario.SalarioBruto / 6;

            // Total com DSR
            double totalComDSR = salario.SalarioBruto + salario.DSR;

            // INSS progressivo 2024 simplificado
            if (totalComDSR <= 1320) salario.INSS = totalComDSR * 0.075;
            else if (totalComDSR <= 2571.29) salario.INSS = ((totalComDSR - 1320) * 0.09) + (1320 * 0.075);
            else if (totalComDSR <= 3856.94) salario.INSS = ((totalComDSR - 2571.29) * 0.12) + (1320 * 0.075) + ((2571.29 - 1320) * 0.09);
            else if (totalComDSR <= 7507.49) salario.INSS = ((totalComDSR - 3856.94) * 0.14) + (1320 * 0.075) + ((2571.29 - 1320) * 0.09) + ((3856.94 - 2571.29) * 0.12);
            else salario.INSS = 876.97; // teto INSS

            // Base para IR
            double baseIR = totalComDSR - salario.INSS;

            // IR simplificado progressivo (sem deduções)
            if (baseIR <= 2112) salario.IR = 0;
            else if (baseIR <= 2826.65) salario.IR = (baseIR - 2112) * 0.075;
            else if (baseIR <= 3751.05) salario.IR = (baseIR - 2826.65) * 0.15 + ((2826.65 - 2112) * 0.075);
            else if (baseIR <= 4664.68) salario.IR = (baseIR - 3751.05) * 0.225 + ((3751.05 - 2826.65) * 0.15) + ((2826.65 - 2112) * 0.075);
            else salario.IR = (baseIR - 4664.68) * 0.275 + ((4664.68 - 3751.05) * 0.225) + ((3751.05 - 2826.65) * 0.15) + ((2826.65 - 2112) * 0.075);

            // Salário líquido
            salario.SalarioLiquido = totalComDSR - salario.INSS - salario.IR;

            Resultado =
                $"Salário Bruto: R$ {salario.SalarioBruto:F2}\n" +
                $"DSR: R$ {salario.DSR:F2}\n" +
                $"INSS: R$ {salario.INSS:F2}\n" +
                $"IR: R$ {salario.IR:F2}\n" +
                $"Salário Líquido: R$ {salario.SalarioLiquido:F2}";
        }

        public event PropertyChangedEventHandler? PropertyChanged;


        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}



