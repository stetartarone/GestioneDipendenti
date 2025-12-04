using System.ComponentModel.DataAnnotations;

namespace GestioneDipendenti.Models
{
    public class Impiegato
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Il campo Nome è obbligatorio")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Il campo Cognome è obbligatorio")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Il campo Email è obbligatorio")]
        [EmailAddress(ErrorMessage ="Email non valida")];
        public string Email { get; set; }
        public string Phone { get; set; }
        [Required(ErrorMessage = "La posizione è obbligatoria")]
        public string Position { get; set; }
    }
}
