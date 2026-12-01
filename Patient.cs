namespace HospitalERSystem
{
    public class Patient
    {
        public int PatientId { get; }
        public string Name { get; set; }
        public int Severity { get; set; }
        public string MedicalHistory { get; set; }

        public Patient(int id, string name, int severity, string history)
        {
            PatientId = id;
            Name = name;
            Severity = severity;
            MedicalHistory = history;
        }
    }
}