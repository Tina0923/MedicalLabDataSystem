namespace _111316118.Models
{
    public class PatientSearchViewModel
    {
        public string PatientId { get; set; }
        public string Name { get; set; }
        public string Birthday { get; set; }
        public string Gender { get; set; }
        public string PhoneNumber { get; set; }
        public List<Patient> Patients { get; set; }
    }
}
