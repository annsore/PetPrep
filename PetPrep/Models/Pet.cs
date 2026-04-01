using System.ComponentModel.DataAnnotations;

namespace PetPrep.Models
{
    public class Pet
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Species { get; set; }

        public string? Breed { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string? Allergies { get; set; }

        public string? OwnerId { get; set; }

        public ApplicationUser? Owner { get; set; }
    }
}
