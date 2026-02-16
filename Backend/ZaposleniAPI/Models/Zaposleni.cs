using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ZaposleniAPI.Models
{
    public class Zaposleni
    {
        [Key]
        [Required]
        [StringLength(13, MinimumLength = 13)]
        public string Jmbg { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Ime { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Prezime { get; set; } = string.Empty;

        [Required]
        public DateTime DatumRodjenja { get; set; }

        [StringLength(20)]
        public string? BrojTelefona { get; set; }

        [EmailAddress]
        [StringLength(255)]
        public string? Email { get; set; }

        [JsonIgnore]
        public virtual ICollection<Pozicija>? Pozicije { get; set; } = new List<Pozicija>();
        [JsonIgnore]
        public virtual ICollection<Plata>? Plate { get; set; } = new List<Plata>();
        [JsonIgnore]
        public virtual ICollection<Projekat>? ProjektiKaoMenadzer { get; set; } = new List<Projekat>();
    }
}
