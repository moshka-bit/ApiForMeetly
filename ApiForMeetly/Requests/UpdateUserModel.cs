namespace ApiForMeetly.Requests
{
    public class UpdateUserModel
    {
        public string FullName { get; set; }
        public int CityId { get; set; }
        public string? About { get; set; }
        public DateOnly Birthdate { get; set; }
        public int GenderId { get; set; }
        public int GoalId { get; set; }
        public int? EducationId { get; set; }
        public int GenderPreferenceId { get; set; }
    }
}
