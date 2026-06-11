using System.ComponentModel.DataAnnotations;

namespace ApiForMeetly.Models
{
    public class EducationLevel
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
