namespace Fronthend.Models
{
    using System.Text.Json.Serialization;

    public class QueueModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("tokenNumber")]
        public int? TokenNumber { get; set; }

        [JsonPropertyName("appointment")]
        public AppointmentInQueue? Appointment { get; set; }

        [JsonPropertyName("patientName")]
        public string? FlatPatientName { get; set; }

        [JsonPropertyName("doctorName")]
        public string? FlatDoctorName { get; set; }

        
        [JsonIgnore]
        public string PatientName => FlatPatientName ?? Appointment?.Patient?.Name ?? "N/A";

        [JsonIgnore]
        public string DoctorName => FlatDoctorName ?? Appointment?.Doctor?.Name ?? "N/A";

        [JsonIgnore]
        public int? AppointmentId => Appointment?.Id ?? (FlatAppointmentId != 0 ? FlatAppointmentId : (int?)null);

        [JsonPropertyName("appointmentId")]
        public int FlatAppointmentId { get; set; }
    }

    public class AppointmentInQueue
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("patient")]
        public UserInQueue? Patient { get; set; }

        [JsonPropertyName("doctor")]
        public UserInQueue? Doctor { get; set; }
    }

    public class UserInQueue
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }
}
