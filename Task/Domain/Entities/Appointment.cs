namespace Task.Domain.Entities
{
    public class Appointment
    {
        public int Id { get; set; }

        public string PatientName { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public string Symptoms { get; set; }

        public DateTime AppointmentDate { get; set; }

        public string Department { get; set; }

        public string Gender { get; set; }

        public TimeOnly Time { get; set; }

    }
}