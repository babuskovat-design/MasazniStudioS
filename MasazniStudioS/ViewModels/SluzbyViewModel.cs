using System.Data.Common;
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
    public class SluzbyViewModel : IEditovatelnyFormular
    {
        // Kolekce všech služeb.
        public ObservableCollection<Sluzba> Sluzby { get; set; }
            = new();

        // Aktuálně vybraná služba.
        public Sluzba? VybranaSluzba { get; set; }

        // Původní stav dat pro kontrolu neuložených změn.
        private string _puvodniStav = "";

        // Příkazy pro tlačítka formuláře.
        public ICommand PridatCommand { get; }
        public ICommand UlozitCommand { get; }
        public ICommand VratitCommand { get; }
        public ICommand SmazatCommand { get; }

        // Konstruktor.
        public SluzbyViewModel()
        {
            PridatCommand = new RelayCommand(Pridat);
            UlozitCommand = new RelayCommand(Ulozit);
            SmazatCommand = new RelayCommand(Smazat);

            VratitCommand = new RelayCommand(
                () => DataHelper.Vratit(NacistData));

            NacistData();
        }

        // Načtení uložených služeb z databáze.
        private void NacistData()
        {
            using var db = new StudioDbContext();

            Sluzby = new ObservableCollection<Sluzba>(
                db.Sluzby
                    .AsNoTracking()
                    .OrderBy(s => s.IdSluzby)
                    .ToList());

            VybranaSluzba = Sluzby.FirstOrDefault();

            _puvodniStav = DataHelper.VytvoritOtisk(Sluzby);
        }

        // Kontrola neuložených změn.
        public bool MaNeulozeneZmeny()
        {
            return _puvodniStav !=
                DataHelper.VytvoritOtisk(Sluzby);
        }

        // Zahození neuložených změn.
        public void ZahoditZmeny()
        {
            NacistData();
        }

        // Přidání nové služby.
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

        // Uložení služeb do databáze.
        private void Ulozit()
        {
            if (!MaNeulozeneZmeny())
            {
                MessageBox.Show(
                    "Nejsou žádné nové změny k uložení.");

                return;
            }

            // Využití společného ukládání.
            if (DataHelper.Ulozit(
                Sluzby, s => s.IdSluzby))
            {
                NacistData();

                MessageBox.Show("Změny byly uloženy.");
            }
        }

        // Smazání vybrané služby.
        private void Smazat()
        {
            // Kontrola výběru služby.
            var vybrana = VybranaSluzba;

            if (vybrana == null)
            {
                MessageBox.Show(
                    "Nejprve vyberte službu, kterou chcete smazat.");

                return;
            }

            // Kontrola neuložených změn.
            if (MaNeulozeneZmeny())
            {
                MessageBox.Show(
                    "Před smazáním služby nejprve uložte nebo vraťte změny.",
                    "Neuložené změny",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            try
            {
                using var db = new StudioDbContext();

                // Vyhledání služby v databázi.
                var sluzba = db.Sluzby.Find(vybrana.IdSluzby);

                if (sluzba == null)
                {
                    MessageBox.Show(
                        "Služba již v databázi neexistuje.");

                    NacistData();
                    return;
                }

                // Integritní omezení.
                // Počítají se i dokončené a zrušené rezervace.
                if (db.Rezervace.Any(
                    r => r.IdSluzby == sluzba.IdSluzby))
                {
                    MessageBox.Show(
                        $"Službu „{sluzba.Nazev}“ nelze smazat, protože " +
                        "je součástí alespoň jedné rezervace.",
                        "Službu nelze smazat",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                // Potvrzení smazání služby.
                var odpoved = MessageBox.Show(
                    $"Opravdu chcete smazat službu „{sluzba.Nazev}“ " +
                    $"(ID {sluzba.IdSluzby})?\n\nTato operace je nevratná.",
                    "Potvrzení smazání",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No);

                // Pokud uživatel nepotvrdí smazání, nic se nestane.
                if (odpoved != MessageBoxResult.Yes)
                {
                    return;
                }

                // Odstranění služby z databáze.
                db.Sluzby.Remove(sluzba);

                db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                MessageBox.Show(
                    "Smazání se nepodařilo. Služba může být mezitím " +
                    "použitá v nové rezervaci. Obnovte seznam služeb.",
                    "Chyba při mazání",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }
            catch (DbException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Chyba databáze");

                return;
            }

            // Aktualizace seznamu po úspěšném smazání.
            Sluzby.Remove(vybrana);

            VybranaSluzba = Sluzby.FirstOrDefault();

            // Aktualizace původního stavu dat.
            _puvodniStav = DataHelper.VytvoritOtisk(Sluzby);

            MessageBox.Show("Služba byla úspěšně smazána.");
        }
    }
}