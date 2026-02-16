using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ZaposleniAPI.Models
{
    public class Pozicija
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(13)]
        public string ZaposleniJmbg { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string NazivPozicije { get; set; } = string.Empty;

        [Required]
        public DateTime DatumOd { get; set; }

        public DateTime? DatumDo { get; set; }

        [ForeignKey("ZaposleniJmbg")]
        [JsonIgnore]
        public virtual Zaposleni? Zaposleni { get; set; } = null!;

        [JsonIgnore]
        public virtual ICollection<RadioNa>? RadioNaVeze { get; set; } = new List<RadioNa>();
    }
}
