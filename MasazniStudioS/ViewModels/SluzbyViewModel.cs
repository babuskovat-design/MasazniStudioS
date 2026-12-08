using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using DataEntity;
using DataEntity.Entities;
using MasazniStudioS.Commands;
using MasazniStudioS.Helpers;
using PropertyChanged;

namespace MasazniStudioS.ViewModels
{
    [AddINotifyPropertyChangedInterface]
    public class SluzbyViewModel : IEditovatelnyFormular
    {
        public ObservableCollection<Sluzba> Sluzby { get; set; }
            = new();

        public Sluzba? VybranaSluzba { get; set; }

        private string _puvodniStav = "";

        public ICommand PridatCommand { get; }
        public ICommand UlozitCommand { get; }
        public ICommand VratitCommand { get; }

        public SluzbyViewModel()
        {
            PridatCommand = new RelayCommand(Pridat);
            UlozitCommand = new RelayCommand(Ulozit);

            VratitCommand = new RelayCommand(
                () => DataHelper.Vratit(NacistData));

            NacistData();
        }

        // Načtení uložených služeb.
        private void NacistData()
        {
            using var db = new StudioDbContext();

            Sluzby = new ObservableCollection<Sluzba>(
                db.Sluzby.OrderBy(s => s.IdSluzby).ToList());

            VybranaSluzba = Sluzby.FirstOrDefault();

            _puvodniStav = DataHelper.VytvoritOtisk(Sluzby);
        }

        // Porovnání aktuálního a původního stavu.
        public bool MaNeulozeneZmeny()
        {
            return _puvodniStav !=
                DataHelper.VytvoritOtisk(Sluzby);
        }

        public void ZahoditZmeny()
        {
            NacistData();
        }

        private void Pridat()
        {
            var novaSluzba = new Sluzba
            {
                Nazev = "",
                DelkaTrvani = 60,
                Cena = 500
            };

            Sluzby.Add(novaSluzba);
            VybranaSluzba = novaSluzba;
        }

        private void Ulozit()
        {
            if (!MaNeulozeneZmeny())
            {
                MessageBox.Show("Nejsou žádné nové změny k uložení.");
                return;
            }

            // Využití společného ukládání.
            if (DataHelper.Ulozit(Sluzby, s => s.IdSluzby))
            {
                NacistData();

                MessageBox.Show("Změny byly uloženy.");
            }
        }
    }
}