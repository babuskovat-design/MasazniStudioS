using System.ComponentModel.DataAnnotations;

namespace DataEntity.Entities
{
    // Třída představuje jednu službu masážního studia.
    // V databázi bude odpovídat tabulce služeb.
    public class Sluzba
    {
        // Primární klíč - jedinečný identifikátor služby.
        [Key]
        public int IdSluzby { get; set; }

        // Název služby je povinný a může mít maximálně 100 znaků.
        [Required(ErrorMessage = "Zadejte název služby.")]
        [MaxLength(100)]
        public string Nazev { get; set; } = string.Empty;

        // Nepovinný popis služby.
        [MaxLength(500)]
        public string? Popis { get; set; }

        // Délka masáže v minutách musí být kladná.
        [Range(1, int.MaxValue,
            ErrorMessage = "Délka masáže musí být kladná.")]
        public int DelkaTrvani { get; set; }

        // Cena služby v korunách musí být kladná.
        // Cena musí být kladná.
        // Hranice rozsahu se načítají nezávisle na jazyku systému.
        [Range(typeof(decimal), "0.01", "999999999",
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "Cena musí být kladná.")]
        public decimal Cena { get; set; }
    }
}