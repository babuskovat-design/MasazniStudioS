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
    public class MaseriViewModel : IEditovatelnyFormular
    {
        // Kolekce všech masérů.
        public ObservableCollection<Maser> Maseri { get; set; }
            = new();

        // Aktuálně vybraný masér.
        public Maser? VybranyMaser { get; set; }

        // Původní stav dat pro kontrolu neuložených změn.
        private string _puvodniStav = "";

        // Příkazy pro tlačítka formuláře.
        public ICommand PridatCommand { get; }
        public ICommand UlozitCommand { get; }
        public ICommand VratitCommand { get; }
        public ICommand SmazatCommand { get; }

        // Konstruktor.
        public MaseriViewModel()
        {
            PridatCommand = new RelayCommand(Pridat);
            UlozitCommand = new RelayCommand(Ulozit);
            SmazatCommand = new RelayCommand(Smazat);

            VratitCommand = new RelayCommand(
                () => DataHelper.Vratit(NacistData));

            NacistData();
        }

        // Načtení masérů z databáze.
        private void NacistData()
        {
            using var db = new StudioDbContext();

            // Zapamatování aktuálně vybraného maséra.
            int? vybraneId = VybranyMaser?.IdMasera;

            VybranyMaser = null;

            Maseri = new ObservableCollection<Maser>(
                db.Maseri
                    .AsNoTracking()
                    .OrderBy(m => m.IdMasera)
                    .ToList());

            // Obnovení původního výběru maséra.
            VybranyMaser = Maseri.FirstOrDefault(
                m => m.IdMasera == vybraneId)
                ?? Maseri.FirstOrDefault();

            _puvodniStav = DataHelper.VytvoritOtisk(Maseri);
        }

        // Kontrola neuložených změn.
        public bool MaNeulozeneZmeny()
        {
            return _puvodniStav !=
                DataHelper.VytvoritOtisk(Maseri);
        }

        // Zahození neuložených změn.
        public void ZahoditZmeny()
        {
            NacistData();
        }

        // Přidání nového maséra.
        private void Pridat()
        {
            var novyMaser = new Maser();

            Maseri.Add(novyMaser);

            VybranyMaser = novyMaser;
        }

        // Uložení masérů do databáze.
        private void Ulozit()
        {
            if (!MaNeulozeneZmeny())
            {
                MessageBox.Show(
                    "Nejsou žádné nové změny k uložení.");

                return;
            }

            if (DataHelper.Ulozit(
                Maseri, m => m.IdMasera))
            {
                NacistData();

                MessageBox.Show("Změny byly uloženy.");
            }
        }

        // Smazání vybraného maséra.
        private void Smazat()
        {
            // Kontrola výběru maséra.
            if (VybranyMaser == null)
            {
                MessageBox.Show(
                    "Nejprve vyberte maséra, kterého chcete smazat.",
                    "Mazání maséra",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            // Kontrola neuložených změn.
            if (MaNeulozeneZmeny())
            {
                MessageBox.Show(
                    "Před smazáním maséra nejprve uložte " +
                    "nebo vraťte provedené změny.",
                    "Neuložené změny",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            int idMasera = VybranyMaser.IdMasera;

            try
            {
                using var db = new StudioDbContext();

                // Vyhledání maséra v databázi.
                var maser = db.Maseri.Find(idMasera);

                if (maser == null)
                {
                    MessageBox.Show(
                        "Masér již v databázi neexistuje.",
                        "Mazání maséra",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    NacistData();
                    return;
                }

                // Integritní omezení.
                // Maséra s existující rezervací nelze smazat.
                bool maRezervace = db.Rezervace.Any(
                    r => r.IdMasera == idMasera);

                if (maRezervace)
                {
                    MessageBox.Show(
                        "Tohoto maséra nelze smazat, protože " +
                        "má v databázi evidované rezervace.\n\n" +
                        "Z důvodu zachování historie rezervací " +
                        "musí masér zůstat v evidenci.",
                        "Maséra nelze smazat",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                // Potvrzení smazání maséra.
                var odpoved = MessageBox.Show(
                    $"Opravdu chcete smazat maséra " +
                    $"{maser.Jmeno} {maser.Prijmeni} " +
                    $"(ID {maser.IdMasera})?\n\n" +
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

                // Odstranění maséra z databáze.
                db.Maseri.Remove(maser);

                db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                MessageBox.Show(
                    "Maséra se nepodařilo smazat. " +
                    "Může být propojen s jinými záznamy.",
                    "Chyba při mazání",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Při mazání maséra došlo k chybě.\n\n" +
                    ex.Message,
                    "Chyba při mazání",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }

            // Aktualizace seznamu masérů.
            NacistData();

            MessageBox.Show(
                "Masér byl úspěšně smazán.",
                "Smazání maséra",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}