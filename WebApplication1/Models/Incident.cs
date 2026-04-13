using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Incident
    {
        public int Id { get; set; }
        [Required ]
        [StringLength(30,MinimumLength =3, ErrorMessage ="warning")]
        public string Ttile { get; set; } = string.Empty;
        [Required]
        [StringLength(200, ErrorMessage = "warning")]
        public string Description { get; set; } = string.Empty;
        [Required]
        public string Severity { get; set; } = string.Empty;
        [Required]
        public string Status { get; set; } = string.Empty;
        [Required]
        public DateTime CreatedAt { get; set; }
        







    }
}
