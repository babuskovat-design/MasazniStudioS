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
    public class ZakazniciViewModel : IEditovatelnyFormular
    {
        // Kolekce všech zákazníků.
        public ObservableCollection<Zakaznik> Zakaznici { get; set; }
            = new();

        // Historie rezervací vybraného zákazníka.
        public ObservableCollection<Rezervace> HistorieRezervaci { get; set; }
            = new();

        // Aktuálně vybraný zákazník.
        public Zakaznik? VybranyZakaznik { get; set; }

        // Původní stav dat pro kontrolu neuložených změn.
        private string _puvodniStav = "";

        // Příkazy pro tlačítka formuláře.
        public ICommand PridatCommand { get; }
        public ICommand UlozitCommand { get; }
        public ICommand VratitCommand { get; }
        public ICommand SmazatCommand { get; }

        // Konstruktor.
        public ZakazniciViewModel()
        {
            PridatCommand = new RelayCommand(Pridat);
            UlozitCommand = new RelayCommand(Ulozit);
            SmazatCommand = new RelayCommand(Smazat);

            VratitCommand = new RelayCommand(
                () => DataHelper.Vratit(NacistData));

            NacistData();
        }

        // Načtení zákazníků z databáze.
        private void NacistData()
        {
            using var db = new StudioDbContext();

            // Zapamatování aktuálně vybraného zákazníka.
            int? vybraneId = VybranyZakaznik?.IdZakaznika;

            VybranyZakaznik = null;

            Zakaznici = new ObservableCollection<Zakaznik>(
                db.Zakaznici
                    .AsNoTracking()
                    .OrderBy(z => z.IdZakaznika)
                    .ToList());

            // Obnovení původního výběru zákazníka.
            VybranyZakaznik = Zakaznici.FirstOrDefault(
                z => z.IdZakaznika == vybraneId)
                ?? Zakaznici.FirstOrDefault();

            _puvodniStav = DataHelper.VytvoritOtisk(Zakaznici);
        }

        // Automatické načtení historie při změně zákazníka.
        private void OnVybranyZakaznikChanged()
        {
            NacistHistoriiRezervaci();
        }

        // Načtení historie rezervací vybraného zákazníka.
        public void NacistHistoriiRezervaci()
        {
            // Nový nebo nevybraný zákazník nemá historii.
            if (VybranyZakaznik == null ||
                VybranyZakaznik.IdZakaznika == 0)
            {
                HistorieRezervaci.Clear();
                return;
            }

            using var db = new StudioDbContext();

            int idZakaznika = VybranyZakaznik.IdZakaznika;

            HistorieRezervaci = new ObservableCollection<Rezervace>(
                db.Rezervace
                    .AsNoTracking()
                    .Include(r => r.Sluzba)
                    .Include(r => r.Maser)
                    .Where(r => r.IdZakaznika == idZakaznika)
                    .OrderByDescending(r => r.DatumCasZacatku)
                    .ToList());
        }

        // Kontrola neuložených změn.
        public bool MaNeulozeneZmeny()
        {
            return _puvodniStav !=
                DataHelper.VytvoritOtisk(Zakaznici);
        }

        // Zahození neuložených změn.
        public void ZahoditZmeny()
        {
            NacistData();
        }

        // Přidání nového zákazníka.
        private void Pridat()
        {
            var novyZakaznik = new Zakaznik();

            Zakaznici.Add(novyZakaznik);

            VybranyZakaznik = novyZakaznik;
        }

        // Uložení zákazníků do databáze.
        private void Ulozit()
        {
            if (!MaNeulozeneZmeny())
            {
                MessageBox.Show(
                    "Nejsou žádné nové změny k uložení.");

                return;
            }

            if (DataHelper.Ulozit(
                Zakaznici, z => z.IdZakaznika))
            {
                NacistData();

                MessageBox.Show("Změny byly uloženy.");
            }
        }

        // Smazání vybraného zákazníka.
        private void Smazat()
        {
            // Kontrola výběru zákazníka.
            if (VybranyZakaznik == null)
            {
                MessageBox.Show(
                    "Nejprve vyberte zákazníka, kterého chcete smazat.",
                    "Mazání zákazníka",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            // Kontrola neuložených změn.
            if (MaNeulozeneZmeny())
            {
                MessageBox.Show(
                    "Před smazáním zákazníka nejprve uložte " +
                    "nebo vraťte provedené změny.",
                    "Neuložené změny",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            int idZakaznika = VybranyZakaznik.IdZakaznika;

            try
            {
                using var db = new StudioDbContext();

                // Vyhledání zákazníka v databázi.
                var zakaznik = db.Zakaznici.Find(idZakaznika);

                if (zakaznik == null)
                {
                    MessageBox.Show(
                        "Zákazník již v databázi neexistuje.",
                        "Mazání zákazníka",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    NacistData();
                    return;
                }

                // Integritní omezení.
                // Zákazníka s existující rezervací nelze smazat.
                bool maRezervace = db.Rezervace.Any(
                    r => r.IdZakaznika == idZakaznika);

                if (maRezervace)
                {
                    MessageBox.Show(
                        "Tohoto zákazníka nelze smazat, protože " +
                        "má v databázi evidované rezervace.\n\n" +
                        "Z důvodu zachování historie rezervací " +
                        "musí zákazník zůstat v evidenci.",
                        "Zákazníka nelze smazat",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                // Potvrzení smazání zákazníka.
                var odpoved = MessageBox.Show(
                    $"Opravdu chcete smazat zákazníka " +
                    $"{zakaznik.Jmeno} {zakaznik.Prijmeni} " +
                    $"(ID {zakaznik.IdZakaznika})?\n\n" +
                    "Tato operace je nevratná.",
                    "Potvrzení smazání",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No);

                // Pokud uživatel nepotvrdí smazání, nic se nestane.
                if (odpoved != MessageBoxResult.Yes)
                {
                    return;
                }

                // Odstranění zákazníka z databáze.
                db.Zakaznici.Remove(zakaznik);

                db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                MessageBox.Show(
                    "Zákazníka se nepodařilo smazat. " +
                    "Může být propojen s jinými záznamy.",
                    "Chyba při mazání",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Při mazání zákazníka došlo k chybě.\n\n" +
                    ex.Message,
                    "Chyba při mazání",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }

            // Aktualizace seznamu zákazníků.
            NacistData();

            MessageBox.Show(
                "Zákazník byl úspěšně smazán.",
                "Smazání zákazníka",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}