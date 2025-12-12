using DevLancer.Api.Models;

namespace Devlancer.Api.Models
{
    public class CategoryGig
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime? CreatedAt { get; set; }
        public ICollection<Gig> Gigs { get; set; } = new List<Gig>();

    }
}
