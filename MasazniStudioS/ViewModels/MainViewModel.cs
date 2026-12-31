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
        // Vytvoření jednotlivých ViewModelů.
        private readonly SluzbyViewModel _sluzby = new();
        private readonly MaseriViewModel _maseri = new();
        private readonly ZakazniciViewModel _zakaznici = new();
        private readonly RezervaceViewModel _rezervace = new();
        private readonly StatistikyViewModel _statistiky = new();

        // Funkce pro kontrolu neplatných vstupů v rozhraní.
        private readonly Func<bool> _maNeplatnyVstup;

        // Aktuálně zobrazený formulář.
        public object AktualniViewModel { get; set; }

        // Příkazy pro tlačítka hlavního menu.
        public ICommand SluzbyCommand { get; }
        public ICommand MaseriCommand { get; }
        public ICommand ZakazniciCommand { get; }
        public ICommand RezervaceCommand { get; }
        public ICommand StatistikyCommand { get; }

        // Konstruktor hlavního ViewModelu.
        public MainViewModel(Func<bool>? maNeplatnyVstup = null)
        {
            _maNeplatnyVstup = maNeplatnyVstup ?? (() => false);

            // Výchozí formulář po spuštění aplikace.
            AktualniViewModel = _sluzby;

            SluzbyCommand = new RelayCommand(
                () => PrepnoutFormular(_sluzby));

            MaseriCommand = new RelayCommand(
                () => PrepnoutFormular(_maseri));

            ZakazniciCommand = new RelayCommand(
                () => PrepnoutFormular(_zakaznici));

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
            // Kontrola, zda už není formulář otevřený.
            if (ReferenceEquals(AktualniViewModel, novyFormular))
            {
                return;
            }

            // Kontrola neuložených změn.
            if (!PotvrditOdchod())
            {
                return;
            }

            // Zahození nepotvrzených změn.
            if (AktualniViewModel is IEditovatelnyFormular formular)
            {
                formular.ZahoditZmeny();
            }

            // Aktualizace nabídek pro rezervace.
            if (novyFormular == _rezervace)
            {
                _rezervace.NacistNabidky();
            }

            // Aktualizace historie rezervací zákazníka.
            if (novyFormular == _zakaznici)
            {
                _zakaznici.NacistHistoriiRezervaci();
            }

            // Aktualizace statistik.
            if (novyFormular == _statistiky)
            {
                _statistiky.NacistStatistiky();
            }

            // Zobrazení vybraného formuláře.
            AktualniViewModel = novyFormular;
        }
    }
}