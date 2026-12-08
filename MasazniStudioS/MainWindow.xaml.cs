using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MasazniStudioS.ViewModels;

namespace MasazniStudioS
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainViewModel(
                () => ObsahujeNeplatnyVstup(this));

            // Kontrola při zavírání hlavního okna.
            Closing += MainWindow_Closing;
        }

        // Zjištění chyb ve vstupních polích WPF.
        private bool ObsahujeNeplatnyVstup(DependencyObject prvek)
        {
            if (Validation.GetHasError(prvek))
            {
                return true;
            }

            for (int i = 0;
                i < VisualTreeHelper.GetChildrenCount(prvek);
                i++)
            {
                if (ObsahujeNeplatnyVstup(
                    VisualTreeHelper.GetChild(prvek, i)))
                {
                    return true;
                }
            }

            return false;
        }

        private void MainWindow_Closing(
            object? sender, CancelEventArgs e)
        {
            // Pokud uživatel nechce zahodit změny,
            // zavření aplikace se zruší.
            if (DataContext is MainViewModel vm)
            {
                e.Cancel = !vm.PotvrditOdchod();
            }
        }
    }
}