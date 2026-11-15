namespace SCMS_WinForms.Models;

public class Patient
{
    public int Id { get; set; }
    public string PatientCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PatientType { get; set; } = "Student"; // Student, Teacher, Staff, Visitor
    public string GradeLevel { get; set; } = string.Empty; // e.g. "Grade 10", "Faculty"
    public string Section { get; set; } = string.Empty;    // e.g. "St. Peter", "Science Dept"
    public string Gender { get; set; } = "Female";
    public int Age { get; set; }
    public string DateOfBirth { get; set; } = string.Empty;
    public string BloodType { get; set; } = "Unknown";
    public string KnownAllergies { get; set; } = "None";
    public string EmergencyContactName { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public string EmergencyContactRelation { get; set; } = "Parent";
    public string MedicalNotes { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsArchived { get; set; } = false;
}

public class Medicine
{
    public int Id { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public string GenericName { get; set; } = string.Empty;
    public string Category { get; set; } = "General"; // Analgesic, Antipyretic, Antacid, Antihistamine, First Aid, etc.
    public string Dosage { get; set; } = string.Empty; // e.g. "500mg", "10mg", "60ml"
    public string DosageForm { get; set; } = "Tablet"; // Tablet, Capsule, Syrup, Ointment, Liquid, Bandage
    public string Unit { get; set; } = "pcs"; // pcs, strips, bottles, boxes
    public int CurrentStock { get; set; }
    public int ReorderLevel { get; set; } = 15;
    public string BatchNumber { get; set; } = string.Empty;
    public string ExpiryDate { get; set; } = string.Empty; // YYYY-MM-DD
    public string Supplier { get; set; } = string.Empty;
    public string StorageLocation { get; set; } = "Cabinet A";
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    public bool IsArchived { get; set; } = false;

    public string StockStatus
    {
        get
        {
            if (IsExpired) return "Expired";
            if (IsExpiringSoon) return "Expiring";
            if (CurrentStock <= 0) return "Out of Stock";
            if (CurrentStock <= ReorderLevel) return "Low Stock";
            return "In Stock";
        }
    }

    public int? DaysUntilExpiry
    {
        get
        {
            if (DateTime.TryParse(ExpiryDate, out var exp))
            {
                return (int)(exp.Date - DateTime.Today).TotalDays;
            }
            return null;
        }
    }

    public bool IsExpiringSoon
    {
        get
        {
            var days = DaysUntilExpiry;
            return days.HasValue && days.Value >= 0 && days.Value <= 14;
        }
    }

    public bool IsExpired
    {
        get
        {
            if (DateTime.TryParse(ExpiryDate, out var exp))
            {
                return exp.Date < DateTime.Today;
            }
            return false;
        }
    }

    public bool IsNearExpiry
    {
        get
        {
            if (DateTime.TryParse(ExpiryDate, out var exp))
            {
                var days = (exp.Date - DateTime.Today).TotalDays;
                return days >= 0 && days <= 60;
            }
            return false;
        }
    }
}

public class ClinicVisit
{
    public int Id { get; set; }
    public string VisitCode { get; set; } = string.Empty;
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string PatientCode { get; set; } = string.Empty;
    public string PatientType { get; set; } = "Student";
    public string GradeAndSection { get; set; } = string.Empty;
    public string KnownAllergies { get; set; } = "None";
    public DateTime VisitDate { get; set; } = DateTime.UtcNow;
    public string TimeIn { get; set; } = string.Empty;
    public string TimeOut { get; set; } = string.Empty;
    public string ChiefComplaint { get; set; } = string.Empty;
    public double? TemperatureCelsius { get; set; }
    public string BloodPressure { get; set; } = string.Empty;
    public int? PulseRate { get; set; }
    public int? RespiratoryRate { get; set; }
    public int? OxygenSaturation { get; set; }
    public string PhysicalAssessment { get; set; } = string.Empty;
    public string TreatmentGiven { get; set; } = string.Empty;
    public int? MedicineId { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public int MedicineQuantity { get; set; } = 0;
    public string Disposition { get; set; } = "Returned to Class"; // Returned to Class, Bed Rest in Clinic, Sent Home, Referred to Hospital
    public string AttendingNurse { get; set; } = "Nurse Joyce Alcantara, RN";
    public string Remarks { get; set; } = string.Empty;
    public bool IsArchived { get; set; } = false;
}

public class StockTransaction
{
    public int Id { get; set; }
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
    public int MedicineId { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public string TransactionType { get; set; } = "Stock-In"; // Stock-In, Dispensed, Adjustment, Disposal
    public int Quantity { get; set; }
    public int BalanceAfter { get; set; }
    public string Reference { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = "School Nurse";
    public string Notes { get; set; } = string.Empty;
}

public class DashboardStats
{
    public int TotalPatients { get; set; }
    public int VisitsToday { get; set; }
    public int ActiveRestingPatients { get; set; }
    public int LowStockCount { get; set; }
    public int ExpiredOrNearExpiryCount { get; set; }
    public int TotalMedicines { get; set; }
    public List<ClinicVisit> RecentVisits { get; set; } = new();
    public List<Medicine> LowStockMedicines { get; set; } = new();
    public List<DayTrend> VisitTrends { get; set; } = new();
    public List<ComplaintStat> TopComplaints { get; set; } = new();
}

public class DayTrend
{
    public string Date { get; set; } = string.Empty;
    public string DayName { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class ComplaintStat
{
    public string Complaint { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class CreateVisitDto
{
    public int PatientId { get; set; }
    public string TimeIn { get; set; } = string.Empty;
    public string TimeOut { get; set; } = string.Empty;
    public string ChiefComplaint { get; set; } = string.Empty;
    public double? TemperatureCelsius { get; set; }
    public string BloodPressure { get; set; } = string.Empty;
    public int? PulseRate { get; set; }
    public int? RespiratoryRate { get; set; }
    public int? OxygenSaturation { get; set; }
    public string PhysicalAssessment { get; set; } = string.Empty;
    public string TreatmentGiven { get; set; } = string.Empty;
    public int? MedicineId { get; set; }
    public int MedicineQuantity { get; set; } = 0;
    public string Disposition { get; set; } = "Returned to Class";
    public string AttendingNurse { get; set; } = "Nurse Joyce Alcantara, RN";
    public string Remarks { get; set; } = string.Empty;
}

public class RestockDto
{
    public int MedicineId { get; set; }
    public int Quantity { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public string ExpiryDate { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = "School Nurse";
}

public class UserAccount
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = "Nurse"; // Admin, Nurse, Staff
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public static class ClinicSession
{
    public static UserAccount? CurrentUser { get; set; }
}


