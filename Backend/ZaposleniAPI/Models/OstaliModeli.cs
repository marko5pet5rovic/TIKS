    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Text.Json.Serialization;

    namespace ZaposleniAPI.Models
    {
        public class Plata
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [StringLength(13)]
            public string ZaposleniJmbg { get; set; } = string.Empty;

            [Required]
            [Range(0.01, double.MaxValue)]
            public decimal Iznos { get; set; }

            [Required]
            public DateTime DatumIsplate { get; set; }

            [ForeignKey("ZaposleniJmbg")]
            [JsonIgnore]
            public virtual Zaposleni? Zaposleni { get; set; } = null!;
        }

        public class Projekat
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [StringLength(13)]
            public string MenadzerJmbg { get; set; } = string.Empty;

            [Required]
            public DateTime DatumOd { get; set; }

            public DateTime? DatumDo { get; set; }

            [ForeignKey("MenadzerJmbg")]
            [JsonIgnore]
            public virtual Zaposleni? Menadzer { get; set; } = null!;
            [JsonIgnore]
            public virtual ICollection<RadioNa>? RadioNaVeze { get; set; } = new List<RadioNa>();
        }

        public class RadioNa
        {
            [Key]
            public int Id { get; set; }

            [Required]
            public int ProjekatId { get; set; }

            [Required]
            public int PozicijaId { get; set; }

            [StringLength(1000)]
            public string? Opis { get; set; }

            [ForeignKey("ProjekatId")]
            [JsonIgnore]
            public virtual Projekat? Projekat { get; set; } = null!;

            [ForeignKey("PozicijaId")]
            [JsonIgnore]
            public virtual Pozicija? Pozicija { get; set; } = null!;
        }
    }
