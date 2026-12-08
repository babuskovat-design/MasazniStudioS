using System.Linq;
using System.Windows.Input;
using DataEntity;
using MasazniStudioS.Commands;
using PropertyChanged;

namespace MasazniStudioS.ViewModels
{
    [AddINotifyPropertyChangedInterface]
    public class StatistikyViewModel
    {
        // Hodnoty zobrazované ve statistickém přehledu.
        public int PocetRezervaci { get; set; }
        public int DokonceneRezervace { get; set; }
        public int ZruseneRezervace { get; set; }
        public int PocetMaseru { get; set; }
        public int PocetSluzeb { get; set; }
        public decimal CelkoveTrzby { get; set; }

        public ICommand AktualizovatCommand { get; }

        public StatistikyViewModel()
        {
            AktualizovatCommand = new RelayCommand(NacistStatistiky);

            NacistStatistiky();
        }

        // Výpočet statistik z uložených databázových záznamů.
        public void NacistStatistiky()
        {
            using var db = new StudioDbContext();

            // Počet všech evidovaných rezervací.
            PocetRezervaci = db.Rezervace.Count();

            // Počet rezervací podle jejich stavu.
            DokonceneRezervace = db.Rezervace
                .Count(r => r.Stav == "Dokončená");

            ZruseneRezervace = db.Rezervace
                .Count(r => r.Stav == "Zrušená");

            PocetMaseru = db.Maseri.Count();

            PocetSluzeb = db.Sluzby.Count();

            // Do tržeb započítáváme pouze dokončené rezervace.
            CelkoveTrzby = db.Rezervace
                .Where(r => r.Stav == "Dokončená")
                .Sum(r => (decimal?)r.KonecnaCena) ?? 0;
        }
    }
}