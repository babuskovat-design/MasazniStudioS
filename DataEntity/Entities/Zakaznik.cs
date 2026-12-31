using System.ComponentModel.DataAnnotations;

namespace DataEntity.Entities
{
    // Třída představuje jednoho zákazníka.
    public class Zakaznik
    {
        // Primární klíč zákazníka.
        [Key]
        public int IdZakaznika { get; set; }

        [Required(ErrorMessage = "Zadejte jméno.")]
        [MaxLength(50)]
        public string Jmeno { get; set; } = string.Empty;

        [Required(ErrorMessage = "Zadejte příjmení.")]
        [MaxLength(50)]
        public string Prijmeni { get; set; } = string.Empty;

        [Required(ErrorMessage = "Zadejte telefon.")]
        [Phone(ErrorMessage = "Neplatné telefonní číslo.")]
        [MaxLength(30)]
        public string Telefon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Zadejte e-mail.")]
        [EmailAddress(ErrorMessage = "Neplatný e-mail.")]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;
    }
}