using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiForMeetly.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public DateOnly Birthdate { get; set; }
        public string? About { get; set; }
        public DateTime CreatedAt { get; set; }

        // Внешние ключи
        [ForeignKey("Role")]
        public int RoleId { get; set; }
        public Role Role { get; set; }

        [ForeignKey("Gender")]
        public int GenderId { get; set; }
        public Gender Gender { get; set; }

        [ForeignKey("Goal")]
        public int GoalId { get; set; }
        public Goal Goal { get; set; }

        [ForeignKey("Education")]
        public int? EducationId { get; set; }
        public EducationLevel Education { get; set; }

        [ForeignKey("City")]
        public int CityId { get; set; }
        public City City { get; set; }

        
        [ForeignKey("GenderPreference")]
        public int GenderPreferenceId { get; set; }
        public GenderPreference GenderPreference { get; set; }
    }
}
