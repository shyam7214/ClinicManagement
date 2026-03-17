using System.Text.Json.Serialization;

namespace Fronthend.Models
{
    
    public class AddPrescriptionRequest
    {
        public int AppointmentId { get; set; }
        public List<PrescriptionMedicineModel> Medicines { get; set; } = new();
        public string? Notes { get; set; }
    }

    public class AddReportRequest
    {
        [JsonPropertyName("appointmentId")]
        public int AppointmentId { get; set; }
        [JsonPropertyName("diagnosis")]
        public string Diagnosis { get; set; } = "";
        [JsonPropertyName("testRecommended")]
        public string? TestRecommended { get; set; }
        [JsonPropertyName("remarks")]
        public string? Remarks { get; set; }
    }

    public class UpdateQueueStatusRequest
    {
        public string Status { get; set; } = ""; 
    }

    public class AppointmentModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("appointmentDate")]
        public string? AppointmentDate { get; set; }

        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("doctor")]
        public UserInQueue? Doctor { get; set; }

        [JsonPropertyName("doctorName")]
        public string? FlatDoctorName { get; set; }

        [JsonPropertyName("patient")]
        public UserInQueue? Patient { get; set; }

        [JsonPropertyName("patientName")]
        public string? FlatPatientName { get; set; }

        [JsonIgnore]
        public string DoctorName => FlatDoctorName ?? Doctor?.Name ?? "N/A";

        [JsonIgnore]
        public string PatientName => FlatPatientName ?? Patient?.Name ?? "N/A";
    }

    public class BookAppointmentRequest
    {
        public string AppointmentDate { get; set; } = "";
        public string TimeSlot { get; set; } = "";
    }

    public class PrescriptionModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("notes")]
        public string? Notes { get; set; }

        [JsonPropertyName("medicines")]
        public List<PrescriptionMedicineModel> Medicines { get; set; } = new();

        [JsonPropertyName("dateIssued")]
        public string? DateIssued { get; set; }

        [JsonPropertyName("appointment")]
        public AppointmentInQueue? Appointment { get; set; }

        [JsonPropertyName("doctorName")]
        public string? FlatDoctorName { get; set; }

        
        [JsonIgnore]
        public string? DoctorName => FlatDoctorName ?? Appointment?.Doctor?.Name ?? "N/A";
        public string? Medication => Medicines.FirstOrDefault()?.Name;
        public string? Dosage => Medicines.FirstOrDefault()?.Dosage;
    }

    public class PrescriptionMedicineModel
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        [JsonPropertyName("dosage")]
        public string? Dosage { get; set; }
        [JsonPropertyName("duration")]
        public string? Duration { get; set; }
    }

    public class ReportModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("diagnosis")]
        public string? Diagnosis { get; set; }

        [JsonPropertyName("testRecommended")]
        public string? TestRecommended { get; set; }

        [JsonPropertyName("remarks")]
        public string? Remarks { get; set; }

        [JsonPropertyName("date")]
        public string? Date { get; set; }

        [JsonPropertyName("appointment")]
        public AppointmentInQueue? Appointment { get; set; }

        [JsonPropertyName("doctorName")]
        public string? FlatDoctorName { get; set; }

        
        [JsonIgnore]
        public string? DoctorName => FlatDoctorName ?? Appointment?.Doctor?.Name ?? "N/A";
        public string? Title => Diagnosis;
    }

    public class PatientDashboardModel
    {
        public List<AppointmentModel> Appointments { get; set; } = new();
        public List<PrescriptionModel> Prescriptions { get; set; } = new();
        public List<ReportModel> Reports { get; set; } = new();
        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
