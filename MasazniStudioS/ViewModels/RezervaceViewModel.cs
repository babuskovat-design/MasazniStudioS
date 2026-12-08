using System;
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
    public class RezervaceViewModel : IEditovatelnyFormular
    {
        public ObservableCollection<Rezervace> Rezervace { get; set; }
            = new();

        public ObservableCollection<Sluzba> Sluzby { get; set; }
            = new();

        public ObservableCollection<Maser> Maseri { get; set; }
            = new();

        public Rezervace? VybranaRezervace { get; set; }

        private string _puvodniStav = "";

        public string[] Stavy { get; } =
        {
            "Vytvořená",
            "Potvrzená",
            "Dokončená",
            "Zrušená"
        };

        public ICommand PridatCommand { get; }
        public ICommand UlozitCommand { get; }
        public ICommand VratitCommand { get; }

        public RezervaceViewModel()
        {
            PridatCommand = new RelayCommand(Pridat);
            UlozitCommand = new RelayCommand(Ulozit);

            VratitCommand = new RelayCommand(
                () => DataHelper.Vratit(NacistData));

            NacistData();
        }

        // Načtení nabídky pro rozbalovací seznamy.
        public void NacistNabidky()
        {
            using var db = new StudioDbContext();

            Sluzby = new ObservableCollection<Sluzba>(
                db.Sluzby.ToList());

            Maseri = new ObservableCollection<Maser>(
                db.Maseri.ToList());
        }

        private void NacistData()
        {
            using var db = new StudioDbContext();

            VybranaRezervace = null;

            NacistNabidky();

            Rezervace = new ObservableCollection<Rezervace>(
                db.Rezervace
                    .OrderBy(r => r.DatumCasZacatku)
                    .ToList());

            VybranaRezervace = Rezervace.FirstOrDefault();

            _puvodniStav = DataHelper.VytvoritOtisk(Rezervace);
        }

        public bool MaNeulozeneZmeny()
        {
            return _puvodniStav !=
                DataHelper.VytvoritOtisk(Rezervace);
        }

        public void ZahoditZmeny()
        {
            NacistData();
        }

        private void Pridat()
        {
            if (Sluzby.Count == 0 || Maseri.Count == 0)
            {
                MessageBox.Show(
                    "Nejprve přidejte službu a maséra.");

                return;
            }

            var sluzba = Sluzby.First();

            var novaRezervace = new Rezervace
            {
                IdSluzby = sluzba.IdSluzby,
                IdMasera = Maseri.First().IdMasera,
                DatumCasZacatku = DateTime.Today.AddHours(9),
                DelkaRezervace = sluzba.DelkaTrvani,
                KonecnaCena = sluzba.Cena,
                Stav = "Vytvořená"
            };

            Rezervace.Add(novaRezervace);
            VybranaRezervace = novaRezervace;
        }

        // Kontrola překrývajících se rezervací.
        private bool KontrolaKolizi()
        {
            var aktivni = Rezervace
                .Where(r => r.Stav != "Zrušená")
                .ToList();

            for (int i = 0; i < aktivni.Count; i++)
            {
                for (int j = i + 1; j < aktivni.Count; j++)
                {
                    var prvni = aktivni[i];
                    var druha = aktivni[j];

                    if (prvni.IdMasera != druha.IdMasera)
                    {
                        continue;
                    }

                    var prvniKonec = prvni.DatumCasZacatku
                        .AddMinutes(prvni.DelkaRezervace);

                    var druhyKonec = druha.DatumCasZacatku
                        .AddMinutes(druha.DelkaRezervace);

                    if (prvni.DatumCasZacatku < druhyKonec &&
                        druha.DatumCasZacatku < prvniKonec)
                    {
                        MessageBox.Show(
                            "Masér má v tomto čase již jinou rezervaci.",
                            "Kolize rezervací");

                        return false;
                    }
                }
            }

            return true;
        }

        private void Ulozit()
        {
            if (!MaNeulozeneZmeny())
            {
                MessageBox.Show("Nejsou žádné nové změny k uložení.");
                return;
            }

            // Kontrola vazeb na ostatní databázové tabulky.
            foreach (var rezervace in Rezervace)
            {
                var sluzba = Sluzby.FirstOrDefault(
                    s => s.IdSluzby == rezervace.IdSluzby);

                if (sluzba == null ||
                    !Maseri.Any(m => m.IdMasera == rezervace.IdMasera))
                {
                    MessageBox.Show("Vyberte službu a maséra.");
                    return;
                }

                // Zachování historické délky rezervace.
                if (rezervace.IdRezervace == 0)
                {
                    rezervace.DelkaRezervace = sluzba.DelkaTrvani;
                }
            }

            if (!DataHelper.Validovat(Rezervace))
            {
                return;
            }

            try
            {
                if (!KontrolaKolizi())
                {
                    return;
                }
            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show("Neplatný termín rezervace.");
                return;
            }

            // Společné ukládání rezervací.
            if (DataHelper.Ulozit(Rezervace, r => r.IdRezervace))
            {
                NacistData();

                MessageBox.Show("Rezervace byly uloženy.");
            }
        }
    }
}