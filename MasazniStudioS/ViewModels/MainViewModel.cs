using System;
using System.Windows;
using System.Windows.Input;
using MasazniStudioS.Commands;
using MasazniStudioS.Helpers;
using PropertyChanged;

namespace MasazniStudioS.ViewModels
{
    [AddINotifyPropertyChangedInterface]
    public class MainViewModel
    {
        private readonly SluzbyViewModel _sluzby = new();
        private readonly MaseriViewModel _maseri = new();
        private readonly RezervaceViewModel _rezervace = new();
        private readonly StatistikyViewModel _statistiky = new();

        // Funkce pro kontrolu neplatných vstupů v rozhraní.
        private readonly Func<bool> _maNeplatnyVstup;

        public object AktualniViewModel { get; set; }

        public ICommand SluzbyCommand { get; }
        public ICommand MaseriCommand { get; }
        public ICommand RezervaceCommand { get; }
        public ICommand StatistikyCommand { get; }

        public MainViewModel(Func<bool>? maNeplatnyVstup = null)
        {
            _maNeplatnyVstup = maNeplatnyVstup ?? (() => false);

            AktualniViewModel = _sluzby;

            SluzbyCommand = new RelayCommand(
                () => PrepnoutFormular(_sluzby));

            MaseriCommand = new RelayCommand(
                () => PrepnoutFormular(_maseri));

            RezervaceCommand = new RelayCommand(
                () => PrepnoutFormular(_rezervace));

            StatistikyCommand = new RelayCommand(
                () => PrepnoutFormular(_statistiky));
        }

        // Kontrola před opuštěním aktuálního formuláře.
        public bool PotvrditOdchod()
        {
            bool maZmeny =
                AktualniViewModel is IEditovatelnyFormular formular
                && formular.MaNeulozeneZmeny();

            if (!maZmeny && !_maNeplatnyVstup())
            {
                return true;
            }

            return MessageBox.Show(
                "Formulář obsahuje neuložené změny nebo neplatné údaje.\n\n" +
                "Chcete je zahodit a pokračovat?",
                "Neuložené změny",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning)
                == MessageBoxResult.Yes;
        }

        // Jednotná navigace mezi formuláři.
        private void PrepnoutFormular(object novyFormular)
        {
            if (ReferenceEquals(AktualniViewModel, novyFormular))
            {
                return;
            }

            if (!PotvrditOdchod())
            {
                return;
            }

            if (AktualniViewModel is IEditovatelnyFormular formular)
            {
                formular.ZahoditZmeny();
            }

            if (novyFormular == _rezervace)
            {
                _rezervace.NacistNabidky();
            }

            if (novyFormular == _statistiky)
            {
                _statistiky.NacistStatistiky();
            }

            AktualniViewModel = novyFormular;
        }
    }
}