using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntity.Entities
{
    // Třída představuje jednu rezervaci masáže.
    public class Rezervace
    {
        [Key]
        public int IdRezervace { get; set; }

        // Cizí klíč - propojení s tabulkou služeb.
        public int IdSluzby { get; set; }

        [ForeignKey(nameof(IdSluzby))]
        public Sluzba Sluzba { get; set; } = null!;

        // Cizí klíč - propojení s tabulkou masérů.
        public int IdMasera { get; set; }

        [ForeignKey(nameof(IdMasera))]
        public Maser Maser { get; set; } = null!;

        // Cizí klíč - propojení s tabulkou zákazníků.
        public int IdZakaznika { get; set; }

        [ForeignKey(nameof(IdZakaznika))]
        public Zakaznik Zakaznik { get; set; } = null!;

        // Datum a čas začátku rezervace.
        public DateTime DatumCasZacatku { get; set; } = DateTime.Now;

        // Délka rezervace v minutách.
        [Range(1, int.MaxValue,
            ErrorMessage = "Délka rezervace musí být kladná.")]
        public int DelkaRezervace { get; set; }

        // Cena může být nulová, ale nesmí být záporná.
        // Konečná cena může být nulová, ale nesmí být záporná.
        // Konečná cena může být nulová, ale nesmí být záporná.
        [Range(typeof(decimal), "0", "999999999",
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "Cena nesmí být záporná.")]
        public decimal KonecnaCena { get; set; }

        // Povolené stavy rezervace.
        [Required]
        [MaxLength(20)]
        [RegularExpression("Vytvořená|Potvrzená|Dokončená|Zrušená",
            ErrorMessage = "Neplatný stav rezervace.")]
        public string Stav { get; set; } = "Vytvořená";
    }
}