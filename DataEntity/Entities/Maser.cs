using System.ComponentModel.DataAnnotations;

namespace DataEntity.Entities
{
    // Třída představuje jednoho maséra v databázi.
    public class Maser
    {
        // Primární klíč maséra.
        [Key]
        public int IdMasera { get; set; }

        [Required(ErrorMessage = "Zadejte jméno.")]
        [MaxLength(50)]
        public string Jmeno { get; set; } = string.Empty;

        [Required(ErrorMessage = "Zadejte příjmení.")]
        [MaxLength(50)]
        public string Prijmeni { get; set; } = string.Empty;

        // Kontrola telefonního čísla.
        [Required(ErrorMessage = "Zadejte telefon.")]
        [Phone(ErrorMessage = "Neplatné telefonní číslo.")]
        [MaxLength(30)]
        public string Telefon { get; set; } = string.Empty;

        // Kontrola správného formátu e-mailové adresy.
        [Required(ErrorMessage = "Zadejte e-mail.")]
        [EmailAddress(ErrorMessage = "Neplatný e-mail.")]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;
    }
}