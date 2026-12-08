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
    public class MaseriViewModel : IEditovatelnyFormular
    {
        public ObservableCollection<Maser> Maseri { get; set; }
            = new();

        public Maser? VybranyMaser { get; set; }

        private string _puvodniStav = "";

        public ICommand PridatCommand { get; }
        public ICommand UlozitCommand { get; }
        public ICommand VratitCommand { get; }

        public MaseriViewModel()
        {
            PridatCommand = new RelayCommand(Pridat);
            UlozitCommand = new RelayCommand(Ulozit);

            VratitCommand = new RelayCommand(
                () => DataHelper.Vratit(NacistData));

            NacistData();
        }

        // Načtení masérů z databáze.
        private void NacistData()
        {
            using var db = new StudioDbContext();

            Maseri = new ObservableCollection<Maser>(
                db.Maseri.OrderBy(m => m.IdMasera).ToList());

            VybranyMaser = Maseri.FirstOrDefault();

            _puvodniStav = DataHelper.VytvoritOtisk(Maseri);
        }

        public bool MaNeulozeneZmeny()
        {
            return _puvodniStav !=
                DataHelper.VytvoritOtisk(Maseri);
        }

        public void ZahoditZmeny()
        {
            NacistData();
        }

        private void Pridat()
        {
            var novyMaser = new Maser();

            Maseri.Add(novyMaser);
            VybranyMaser = novyMaser;
        }

        private void Ulozit()
        {
            if (!MaNeulozeneZmeny())
            {
                MessageBox.Show("Nejsou žádné nové změny k uložení.");
                return;
            }

            // Společná validace a ukládání.
            if (DataHelper.Ulozit(Maseri, m => m.IdMasera))
            {
                NacistData();

                MessageBox.Show("Změny byly uloženy.");
            }
        }
    }
}