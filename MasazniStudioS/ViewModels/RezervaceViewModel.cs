using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using DataEntity;
using DataEntity.Entities;
using MasazniStudioS.Commands;
using MasazniStudioS.Helpers;
using Microsoft.EntityFrameworkCore;
using PropertyChanged;

namespace MasazniStudioS.ViewModels
{
    [AddINotifyPropertyChangedInterface]
    public class RezervaceViewModel : IEditovatelnyFormular
    {
        // Kolekce všech rezervací.
        public ObservableCollection<Rezervace> Rezervace { get; set; }
            = new();

        // Kolekce služeb.
        public ObservableCollection<Sluzba> Sluzby { get; set; }
            = new();

        // Kolekce masérů.
        public ObservableCollection<Maser> Maseri { get; set; }
            = new();

        // Kolekce zákazníků.
        public ObservableCollection<Zakaznik> Zakaznici { get; set; }
            = new();

        // Aktuálně vybraná rezervace.
        [AlsoNotifyFor(nameof(VybraneIdSluzby),
                       nameof(KonecnaCena),
                       nameof(DelkaRezervace))]
        public Rezervace? VybranaRezervace { get; set; }

        // Výběr služby a automatické načtení její ceny a délky.
        [AlsoNotifyFor(nameof(KonecnaCena),
                 nameof(DelkaRezervace))]
        public int? VybraneIdSluzby
        {
            get
            {
                return VybranaRezervace?.IdSluzby;
            }

            set
            {
                if (VybranaRezervace == null || value == null)
                {
                    return;
                }

                // Pokud se služba nezměnila, nic nepřepisujeme.
                if (VybranaRezervace.IdSluzby == value.Value)
                {
                    return;
                }

                // Vyhledání služby podle jejího ID.
                var sluzba = Sluzby.FirstOrDefault(
                    s => s.IdSluzby == value.Value);

                if (sluzba == null)
                {
                    return;
                }

                VybranaRezervace.IdSluzby = sluzba.IdSluzby;

                // Automatické doplnění ceny a délky
                // při vytváření nové rezervace.
                if (VybranaRezervace.IdRezervace == 0)
                {
                    VybranaRezervace.KonecnaCena = sluzba.Cena;
                    VybranaRezervace.DelkaRezervace = sluzba.DelkaTrvani;
                }
            }
        }

        // Konečná cena s možností ruční úpravy.
        public decimal KonecnaCena
        {
            get
            {
                return VybranaRezervace?.KonecnaCena ?? 0;
            }

            set
            {
                if (VybranaRezervace != null)
                {
                    VybranaRezervace.KonecnaCena = value;
                }
            }
        }

        // Délka rezervace podle vybrané služby.
        public int DelkaRezervace
        {
            get
            {
                return VybranaRezervace?.DelkaRezervace ?? 0;
            }
        }

        // Původní stav dat pro kontrolu neuložených změn.
        private string _puvodniStav = "";

        // Povolené stavy rezervace.
        public string[] Stavy { get; } =
        {
            "Vytvořená",
            "Potvrzená",
            "Dokončená",
            "Zrušená"
        };

        // Příkazy pro tlačítka formuláře.
        public ICommand PridatCommand { get; }
        public ICommand UlozitCommand { get; }
        public ICommand VratitCommand { get; }

        // Konstruktor.
        public RezervaceViewModel()
        {
            PridatCommand = new RelayCommand(Pridat);
            UlozitCommand = new RelayCommand(Ulozit);

            VratitCommand = new RelayCommand(
                () => DataHelper.Vratit(NacistData));

            NacistData();
        }

        // Aktualizace dat při přechodu na formulář rezervací.
        public void NacistNabidky()
        {
            NacistData();
        }

        // Načtení dat z databáze.
        private void NacistData()
        {
            using var db = new StudioDbContext();

            int? vybraneId = VybranaRezervace?.IdRezervace;

            VybranaRezervace = null;

            // Načtení služeb podle názvu.
            Sluzby = new ObservableCollection<Sluzba>(
                db.Sluzby
                    .AsNoTracking()
                    .OrderBy(s => s.Nazev)
                    .ToList());

            // Načtení masérů podle příjmení.
            Maseri = new ObservableCollection<Maser>(
                db.Maseri
                    .AsNoTracking()
                    .OrderBy(m => m.Prijmeni)
                    .ToList());

            // Načtení zákazníků podle příjmení a jména.
            Zakaznici = new ObservableCollection<Zakaznik>(
                db.Zakaznici
                    .AsNoTracking()
                    .OrderBy(z => z.Prijmeni)
                    .ThenBy(z => z.Jmeno)
                    .ThenBy(z => z.IdZakaznika)
                    .ToList());

            // Načtení rezervací včetně údajů zákazníka.
            Rezervace = new ObservableCollection<Rezervace>(
                db.Rezervace
                    .AsNoTracking()
                    .Include(r => r.Zakaznik)
                    .OrderBy(r => r.DatumCasZacatku)
                    .ToList());

            // Zachování výběru rezervace po načtení.
            VybranaRezervace = Rezervace.FirstOrDefault(
                r => r.IdRezervace == vybraneId)
                ?? Rezervace.FirstOrDefault();

            _puvodniStav = DataHelper.VytvoritOtisk(Rezervace);
        }

        // Kontrola neuložených změn.
        public bool MaNeulozeneZmeny()
        {
            return _puvodniStav !=
                DataHelper.VytvoritOtisk(Rezervace);
        }

        // Zahození neuložených změn.
        public void ZahoditZmeny()
        {
            NacistData();
        }

        // Přidání nové rezervace.
        private void Pridat()
        {
            // Kontrola existence zákazníků.
            if (Zakaznici.Count == 0)
            {
                MessageBox.Show(
                    "Nejprve přidejte a uložte zákazníka v části Zákazníci.");

                return;
            }

            // Kontrola existence služeb a masérů.
            if (Sluzby.Count == 0 || Maseri.Count == 0)
            {
                MessageBox.Show(
                    "Nejprve přidejte službu a maséra.");

                return;
            }

            var sluzba = Sluzby.First();

            var novaRezervace = new Rezervace
            {
                IdZakaznika = 0,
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
            // Zrušené rezervace neblokují termín maséra.
            var aktivni = Rezervace
                .Where(r => r.Stav != "Zrušená")
                .ToList();

            for (int i = 0; i < aktivni.Count; i++)
            {
                for (int j = i + 1; j < aktivni.Count; j++)
                {
                    var prvni = aktivni[i];
                    var druha = aktivni[j];

                    // Kontrolujeme pouze stejného maséra.
                    if (prvni.IdMasera != druha.IdMasera)
                    {
                        continue;
                    }

                    // Výpočet konce první rezervace.
                    var prvniKonec = prvni.DatumCasZacatku
                        .AddMinutes(prvni.DelkaRezervace);

                    // Výpočet konce druhé rezervace.
                    var druhyKonec = druha.DatumCasZacatku
                        .AddMinutes(druha.DelkaRezervace);

                    // Kontrola časového překrývání.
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

        // Uložení rezervací do databáze.
        private void Ulozit()
        {
            if (!MaNeulozeneZmeny())
            {
                MessageBox.Show(
                    "Nejsou žádné nové změny k uložení.");

                return;
            }

            // Kontrola vazeb na ostatní databázové tabulky.
            foreach (var rezervace in Rezervace)
            {
                // Kontrola výběru zákazníka.
                if (!Zakaznici.Any(
                    z => z.IdZakaznika == rezervace.IdZakaznika))
                {
                    VybranaRezervace = rezervace;

                    MessageBox.Show(
                        "Vyberte zákazníka pro tuto rezervaci.");

                    return;
                }

                // Vyhledání vybrané služby.
                var sluzba = Sluzby.FirstOrDefault(
                    s => s.IdSluzby == rezervace.IdSluzby);

                // Kontrola výběru služby a maséra.
                if (sluzba == null ||
                    !Maseri.Any(m => m.IdMasera == rezervace.IdMasera))
                {
                    MessageBox.Show("Vyberte službu a maséra.");

                    return;
                }

                // Kontrola délky nové rezervace.
                if (rezervace.IdRezervace == 0)
                {
                    rezervace.DelkaRezervace = sluzba.DelkaTrvani;
                }
            }

            // Kontrola správnosti zadaných údajů.
            if (!DataHelper.Validovat(Rezervace))
            {
                return;
            }

            // Kontrola kolizí termínů.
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