using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InteresSimple.Maui.Models;

namespace InteresSimple.Maui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        // Variables de instancia para datos de entrada de la IU
        [ObservableProperty]
        private string _capitalInicial;

        [ObservableProperty]
        private string _tasaInteres;

        [ObservableProperty]
        private string _periodos;

        // Variables de instancia para resultado de la UI
        [ObservableProperty]
        public string _interesGenerado;

        [ObservableProperty]
        public string _importeTotalPagado;

        public MainViewModel()
        {
            Limpiar();
        }

        [RelayCommand]
        public void Calcular()
        {
            decimal capitalInicial;
            decimal tasaInteres;
            decimal periodos;

            bool capitalInicialEsValido = decimal.TryParse(CapitalInicial, out capitalInicial);
            bool tasaInteresEsValida = decimal.TryParse(TasaInteres, out tasaInteres);
            bool periodosEsValido = decimal.TryParse(Periodos, out periodos);

            if (capitalInicialEsValido && tasaInteresEsValida && periodosEsValido)
            {
                decimal interes = CalculadoraInteresSimple.CalcularInteresDelPeriodo(capitalInicial, tasaInteres, periodos);
                decimal total = CalculadoraInteresSimple.CalcularImporteTotalPagado(capitalInicial, tasaInteres, periodos);

                InteresGenerado = interes.ToString("C2");
                ImporteTotalPagado = total.ToString("C2");
            }
        }

        [RelayCommand]
        public void Limpiar()
        {
            CapitalInicial = string.Empty;
            TasaInteres = string.Empty;
            Periodos = string.Empty;
            InteresGenerado = string.Empty;
            ImporteTotalPagado = string.Empty;
        }
    }
}