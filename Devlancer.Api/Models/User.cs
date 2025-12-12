using System.ComponentModel.DataAnnotations;

namespace DevLancer.Api.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }
        public string Name { get; set; }

        [MaxLength(50)]
        public string Role { get; set; } = "user";

        public ICollection<Gig> Gigs { get; set; } = new List<Gig>();
        public DateTime? CreatedAt { get; set; }
    }
}
