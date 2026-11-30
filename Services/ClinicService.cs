using System.Text;
using MySqlConnector;
using SCMS_WinForms.Data;
using SCMS_WinForms.Models;

namespace SCMS_WinForms.Services;

public class ClinicService
{
    private readonly ClinicDatabase _db;

    public ClinicService(ClinicDatabase db)
    {
        _db = db;
    }

    #region Patients
    public List<Patient> GetAllPatients(string? search = null, bool archivedOnly = false)
    {
        var list = new List<Patient>();
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        string archiveFilter = archivedOnly
            ? "IsArchived = 1"
            : "(IsArchived = 0 OR IsArchived IS NULL)";

        if (string.IsNullOrWhiteSpace(search))
        {
            cmd.CommandText = $"SELECT * FROM Patients WHERE {archiveFilter} ORDER BY FullName ASC;";
        }
        else
        {
            cmd.CommandText = $@"
                SELECT * FROM Patients 
                WHERE {archiveFilter} AND (FullName LIKE @q OR PatientCode LIKE @q OR GradeLevel LIKE @q OR Section LIKE @q)
                ORDER BY FullName ASC;";
            cmd.Parameters.AddWithValue("@q", $"%{search.Trim()}%");
        }

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(MapPatient(reader));
        }
        return list;
    }

    public Patient? GetPatientById(int id)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Patients WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapPatient(reader) : null;
    }

    public Patient CreatePatient(Patient patient)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        if (string.IsNullOrWhiteSpace(patient.PatientCode))
        {
            patient.PatientCode = GeneratePatientCode(conn, patient.PatientType);
        }

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Patients (PatientCode, FullName, PatientType, GradeLevel, Section, Gender, Age, DateOfBirth, BloodType, KnownAllergies, EmergencyContactName, EmergencyContactPhone, EmergencyContactRelation, MedicalNotes, CreatedAt)
            VALUES (@code, @name, @type, @grade, @sec, @gender, @age, @dob, @blood, @allergies, @ecName, @ecPhone, @ecRel, @notes, NOW());
            SELECT LAST_INSERT_ID();";

        cmd.Parameters.AddWithValue("@code", patient.PatientCode);
        cmd.Parameters.AddWithValue("@name", patient.FullName);
        cmd.Parameters.AddWithValue("@type", patient.PatientType);
        cmd.Parameters.AddWithValue("@grade", patient.GradeLevel);
        cmd.Parameters.AddWithValue("@sec", patient.Section);
        cmd.Parameters.AddWithValue("@gender", patient.Gender);
        cmd.Parameters.AddWithValue("@age", patient.Age);
        cmd.Parameters.AddWithValue("@dob", (object?)patient.DateOfBirth ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@blood", patient.BloodType);
        cmd.Parameters.AddWithValue("@allergies", string.IsNullOrWhiteSpace(patient.KnownAllergies) ? "None" : patient.KnownAllergies);
        cmd.Parameters.AddWithValue("@ecName", (object?)patient.EmergencyContactName ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ecPhone", (object?)patient.EmergencyContactPhone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ecRel", (object?)patient.EmergencyContactRelation ?? "Parent");
        cmd.Parameters.AddWithValue("@notes", (object?)patient.MedicalNotes ?? DBNull.Value);

        patient.Id = Convert.ToInt32(cmd.ExecuteScalar());
        return patient;
    }

    public bool UpdatePatient(Patient patient)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE Patients 
            SET FullName = @name, PatientType = @type, GradeLevel = @grade, Section = @sec, 
                Gender = @gender, Age = @age, DateOfBirth = @dob, BloodType = @blood, 
                KnownAllergies = @allergies, EmergencyContactName = @ecName, EmergencyContactPhone = @ecPhone, 
                EmergencyContactRelation = @ecRel, MedicalNotes = @notes
            WHERE Id = @id;";

        cmd.Parameters.AddWithValue("@id", patient.Id);
        cmd.Parameters.AddWithValue("@name", patient.FullName);
        cmd.Parameters.AddWithValue("@type", patient.PatientType);
        cmd.Parameters.AddWithValue("@grade", patient.GradeLevel);
        cmd.Parameters.AddWithValue("@sec", patient.Section);
        cmd.Parameters.AddWithValue("@gender", patient.Gender);
        cmd.Parameters.AddWithValue("@age", patient.Age);
        cmd.Parameters.AddWithValue("@dob", (object?)patient.DateOfBirth ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@blood", patient.BloodType);
        cmd.Parameters.AddWithValue("@allergies", string.IsNullOrWhiteSpace(patient.KnownAllergies) ? "None" : patient.KnownAllergies);
        cmd.Parameters.AddWithValue("@ecName", (object?)patient.EmergencyContactName ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ecPhone", (object?)patient.EmergencyContactPhone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ecRel", (object?)patient.EmergencyContactRelation ?? "Parent");
        cmd.Parameters.AddWithValue("@notes", (object?)patient.MedicalNotes ?? DBNull.Value);

        return cmd.ExecuteNonQuery() > 0;
    }

    public bool ArchivePatient(int id)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Patients SET IsArchived = 1 WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool RestorePatient(int id)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Patients SET IsArchived = 0 WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool DeletePatient(int id)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Patients WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }
    #endregion

    #region Medicines & Inventory
    public List<Medicine> GetAllMedicines(string? category = null, string? status = null, string? search = null, bool archivedOnly = false)
    {
        var list = new List<Medicine>();
        using var conn = _db.CreateConnection();
        conn.Open();

        // Filter active vs archived
        var query = archivedOnly
            ? "SELECT * FROM Medicines WHERE IsArchived = 1"
            : "SELECT * FROM Medicines WHERE (IsArchived = 0 OR IsArchived IS NULL)";

        bool hasCategory = !string.IsNullOrWhiteSpace(category) && 
                           !category.Equals("All Categories", StringComparison.OrdinalIgnoreCase) && 
                           !category.Equals("All", StringComparison.OrdinalIgnoreCase);

        if (hasCategory)
            query += " AND Category = @cat";
        if (!string.IsNullOrWhiteSpace(search))
            query += " AND (BrandName LIKE @q OR GenericName LIKE @q OR ItemCode LIKE @q)";

        if (hasCategory)
            query += " ORDER BY BrandName ASC;";
        else
            query += " ORDER BY Category ASC, BrandName ASC;";

        using var cmd = conn.CreateCommand();
        cmd.CommandText = query;
        if (hasCategory)
            cmd.Parameters.AddWithValue("@cat", category);
        if (!string.IsNullOrWhiteSpace(search))
            cmd.Parameters.AddWithValue("@q", $"%{search.Trim()}%");

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var med = MapMedicine(reader);
            if (status == "LowStock" && med.CurrentStock > med.ReorderLevel) continue;
            if (status == "OutOfStock" && med.CurrentStock > 0) continue;
            if (status == "Expired" && !med.IsExpired) continue;
            list.Add(med);
        }
        return list;
    }

    public Medicine? GetMedicineById(int id)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Medicines WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapMedicine(reader) : null;
    }

    public string GetNextMedicineItemCode()
    {
        using var conn = _db.CreateConnection();
        conn.Open();
        return GenerateItemCode(conn);
    }

    public Medicine CreateMedicine(Medicine med)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        if (string.IsNullOrWhiteSpace(med.ItemCode))
            med.ItemCode = GenerateItemCode(conn);

        using var transaction = conn.BeginTransaction();
        using var cmd = conn.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"
            INSERT INTO Medicines (ItemCode, BrandName, GenericName, Category, Dosage, DosageForm, Unit, CurrentStock, ReorderLevel, BatchNumber, ExpiryDate, Supplier, StorageLocation, LastUpdated)
            VALUES (@code, @brand, @gen, @cat, @dose, @form, @unit, @stock, @reorder, @batch, @exp, @supp, @loc, NOW());
            SELECT LAST_INSERT_ID();";

        cmd.Parameters.AddWithValue("@code", med.ItemCode);
        cmd.Parameters.AddWithValue("@brand", med.BrandName);
        cmd.Parameters.AddWithValue("@gen", med.GenericName);
        cmd.Parameters.AddWithValue("@cat", med.Category);
        cmd.Parameters.AddWithValue("@dose", (object?)med.Dosage ?? string.Empty);
        cmd.Parameters.AddWithValue("@form", med.DosageForm);
        cmd.Parameters.AddWithValue("@unit", med.Unit);
        cmd.Parameters.AddWithValue("@stock", med.CurrentStock);
        cmd.Parameters.AddWithValue("@reorder", med.ReorderLevel);
        cmd.Parameters.AddWithValue("@batch", (object?)med.BatchNumber ?? string.Empty);
        cmd.Parameters.AddWithValue("@exp", (object?)med.ExpiryDate ?? string.Empty);
        cmd.Parameters.AddWithValue("@supp", (object?)med.Supplier ?? string.Empty);
        cmd.Parameters.AddWithValue("@loc", (object?)med.StorageLocation ?? "Cabinet A");

        med.Id = Convert.ToInt32(cmd.ExecuteScalar());

        if (med.CurrentStock > 0)
        {
            var logCmd = conn.CreateCommand();
            logCmd.Transaction = transaction;
            logCmd.CommandText = @"
                INSERT INTO StockTransactions (TransactionDate, MedicineId, TransactionType, Quantity, BalanceAfter, Reference, PerformedBy, Notes)
                VALUES (NOW(), @mId, 'Stock-In', @qty, @bal, 'Initial Entry', 'School Nurse', 'Initial inventory registration');";
            logCmd.Parameters.AddWithValue("@mId", med.Id);
            logCmd.Parameters.AddWithValue("@qty", med.CurrentStock);
            logCmd.Parameters.AddWithValue("@bal", med.CurrentStock);
            logCmd.ExecuteNonQuery();
        }

        transaction.Commit();
        return med;
    }

    public bool UpdateMedicine(Medicine med)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE Medicines 
            SET BrandName = @brand, GenericName = @gen, Category = @cat, Dosage = @dose,
                DosageForm = @form, Unit = @unit, ReorderLevel = @reorder,
                BatchNumber = @batch, ExpiryDate = @exp, Supplier = @supp, StorageLocation = @loc,
                LastUpdated = NOW()
            WHERE Id = @id;";

        cmd.Parameters.AddWithValue("@id", med.Id);
        cmd.Parameters.AddWithValue("@brand", med.BrandName);
        cmd.Parameters.AddWithValue("@gen", med.GenericName);
        cmd.Parameters.AddWithValue("@cat", med.Category);
        cmd.Parameters.AddWithValue("@dose", (object?)med.Dosage ?? string.Empty);
        cmd.Parameters.AddWithValue("@form", med.DosageForm);
        cmd.Parameters.AddWithValue("@unit", med.Unit);
        cmd.Parameters.AddWithValue("@reorder", med.ReorderLevel);
        cmd.Parameters.AddWithValue("@batch", (object?)med.BatchNumber ?? string.Empty);
        cmd.Parameters.AddWithValue("@exp", (object?)med.ExpiryDate ?? string.Empty);
        cmd.Parameters.AddWithValue("@supp", (object?)med.Supplier ?? string.Empty);
        cmd.Parameters.AddWithValue("@loc", (object?)med.StorageLocation ?? "Cabinet A");

        return cmd.ExecuteNonQuery() > 0;
    }

    public bool ArchiveMedicine(int id)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Medicines SET IsArchived = 1, LastUpdated = NOW() WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool RestoreMedicine(int id)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Medicines SET IsArchived = 0, LastUpdated = NOW() WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool DeleteMedicine(int id)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Medicines WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool RestockMedicine(RestockDto dto)
    {
        if (dto.Quantity <= 0) return false;

        using var conn = _db.CreateConnection();
        conn.Open();

        using var transaction = conn.BeginTransaction();
        try
        {
            var med = GetMedicineById(dto.MedicineId);
            if (med == null) return false;

            var newStock = med.CurrentStock + dto.Quantity;

            using var updateCmd = conn.CreateCommand();
            updateCmd.Transaction = transaction;
            var sql = "UPDATE Medicines SET CurrentStock = @newStock, LastUpdated = NOW()";
            if (!string.IsNullOrWhiteSpace(dto.BatchNumber))
            {
                sql += ", BatchNumber = @batch";
                updateCmd.Parameters.AddWithValue("@batch", dto.BatchNumber);
            }
            if (!string.IsNullOrWhiteSpace(dto.ExpiryDate))
            {
                sql += ", ExpiryDate = @exp";
                updateCmd.Parameters.AddWithValue("@exp", dto.ExpiryDate);
            }
            sql += " WHERE Id = @id;";
            updateCmd.CommandText = sql;
            updateCmd.Parameters.AddWithValue("@newStock", newStock);
            updateCmd.Parameters.AddWithValue("@id", dto.MedicineId);
            updateCmd.ExecuteNonQuery();

            using var logCmd = conn.CreateCommand();
            logCmd.Transaction = transaction;
            logCmd.CommandText = @"
                INSERT INTO StockTransactions (TransactionDate, MedicineId, TransactionType, Quantity, BalanceAfter, Reference, PerformedBy, Notes)
                VALUES (NOW(), @mId, 'Stock-In', @qty, @bal, @ref, @by, @notes);";
            logCmd.Parameters.AddWithValue("@mId", dto.MedicineId);
            logCmd.Parameters.AddWithValue("@qty", dto.Quantity);
            logCmd.Parameters.AddWithValue("@bal", newStock);
            logCmd.Parameters.AddWithValue("@ref", string.IsNullOrWhiteSpace(dto.BatchNumber) ? "Restock Batch" : $"Batch {dto.BatchNumber}");
            logCmd.Parameters.AddWithValue("@by", string.IsNullOrWhiteSpace(dto.PerformedBy) ? "School Nurse" : dto.PerformedBy);
            logCmd.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(dto.Notes) ? "Routine clinic supply replenishment" : dto.Notes);
            logCmd.ExecuteNonQuery();

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
    #endregion

    #region Clinic Visits & Dispensing
    public List<ClinicVisit> GetAllVisits(string? search = null, string? date = null, bool archivedOnly = false)
    {
        var list = new List<ClinicVisit>();
        using var conn = _db.CreateConnection();
        conn.Open();

        string archiveFilter = archivedOnly
            ? "AND (v.IsArchived = 1)"
            : "AND (v.IsArchived = 0 OR v.IsArchived IS NULL)";

        var query = $@"
            SELECT v.*, p.FullName as PatientName, p.PatientCode, p.PatientType, 
                   CONCAT(p.GradeLevel, ' - ', p.Section) as GradeAndSection, p.KnownAllergies,
                   m.BrandName as MedicineBrand, m.Dosage as MedicineDosage
            FROM ClinicVisits v
            JOIN Patients p ON v.PatientId = p.Id
            LEFT JOIN Medicines m ON v.MedicineId = m.Id
            WHERE 1=1 {archiveFilter}";

        if (!string.IsNullOrWhiteSpace(date))
            query += " AND DATE(v.VisitDate) = DATE(@d)";
        if (!string.IsNullOrWhiteSpace(search))
            query += " AND (p.FullName LIKE @q OR p.PatientCode LIKE @q OR v.VisitCode LIKE @q OR v.ChiefComplaint LIKE @q)";
        query += " ORDER BY v.Id DESC;";

        using var cmd = conn.CreateCommand();
        cmd.CommandText = query;
        if (!string.IsNullOrWhiteSpace(date))
            cmd.Parameters.AddWithValue("@d", date);
        if (!string.IsNullOrWhiteSpace(search))
            cmd.Parameters.AddWithValue("@q", $"%{search.Trim()}%");

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(MapClinicVisit(reader));
        return list;
    }

    public bool ArchiveVisit(int id)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE ClinicVisits SET IsArchived = 1 WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool RestoreVisit(int id)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE ClinicVisits SET IsArchived = 0 WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public ClinicVisit? GetVisitById(int id)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT v.*, p.FullName as PatientName, p.PatientCode, p.PatientType, 
                   CONCAT(p.GradeLevel, ' - ', p.Section) as GradeAndSection, p.KnownAllergies,
                   m.BrandName as MedicineBrand, m.Dosage as MedicineDosage
            FROM ClinicVisits v
            JOIN Patients p ON v.PatientId = p.Id
            LEFT JOIN Medicines m ON v.MedicineId = m.Id
            WHERE v.Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapClinicVisit(reader) : null;
    }

    public ClinicVisit CreateVisit(CreateVisitDto dto)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var transaction = conn.BeginTransaction();
        try
        {
            var patient = GetPatientById(dto.PatientId)
                ?? throw new InvalidOperationException("Patient not found.");

            var visitCode = GenerateVisitCode(conn, transaction);
            int remainingStock = 0;

            if (dto.MedicineId.HasValue && dto.MedicineId > 0 && dto.MedicineQuantity > 0)
            {
                var dispensedMed = GetMedicineById(dto.MedicineId.Value)
                    ?? throw new InvalidOperationException("Medicine not found.");

                if (dispensedMed.CurrentStock < dto.MedicineQuantity)
                    throw new InvalidOperationException($"Insufficient stock. Available: {dispensedMed.CurrentStock}");

                remainingStock = dispensedMed.CurrentStock - dto.MedicineQuantity;

                using var decCmd = conn.CreateCommand();
                decCmd.Transaction = transaction;
                decCmd.CommandText = "UPDATE Medicines SET CurrentStock = @rem, LastUpdated = NOW() WHERE Id = @id;";
                decCmd.Parameters.AddWithValue("@rem", remainingStock);
                decCmd.Parameters.AddWithValue("@id", dto.MedicineId.Value);
                decCmd.ExecuteNonQuery();

                using var transCmd = conn.CreateCommand();
                transCmd.Transaction = transaction;
                transCmd.CommandText = @"
                    INSERT INTO StockTransactions (TransactionDate, MedicineId, TransactionType, Quantity, BalanceAfter, Reference, PerformedBy, Notes)
                    VALUES (NOW(), @mId, 'Dispensed', @qty, @bal, @ref, @by, @notes);";
                transCmd.Parameters.AddWithValue("@mId", dto.MedicineId.Value);
                transCmd.Parameters.AddWithValue("@qty", -dto.MedicineQuantity);
                transCmd.Parameters.AddWithValue("@bal", remainingStock);
                transCmd.Parameters.AddWithValue("@ref", visitCode);
                transCmd.Parameters.AddWithValue("@by", string.IsNullOrWhiteSpace(dto.AttendingNurse) ? "School Nurse" : dto.AttendingNurse);
                transCmd.Parameters.AddWithValue("@notes", $"Dispensed to {patient.FullName} ({patient.PatientCode}) for {dto.ChiefComplaint}");
                transCmd.ExecuteNonQuery();
            }

            using var visitCmd = conn.CreateCommand();
            visitCmd.Transaction = transaction;
            visitCmd.CommandText = @"
                INSERT INTO ClinicVisits (VisitCode, PatientId, VisitDate, TimeIn, TimeOut, ChiefComplaint, TemperatureCelsius, BloodPressure, PulseRate, RespiratoryRate, OxygenSaturation, PhysicalAssessment, TreatmentGiven, MedicineId, MedicineQuantity, Disposition, AttendingNurse, Remarks)
                VALUES (@vCode, @pId, NOW(), @tIn, @tOut, @complaint, @temp, @bp, @pulse, @resp, @o2, @assess, @treat, @medId, @medQty, @disp, @nurse, @remarks);
                SELECT LAST_INSERT_ID();";

            visitCmd.Parameters.AddWithValue("@vCode", visitCode);
            visitCmd.Parameters.AddWithValue("@pId", dto.PatientId);
            visitCmd.Parameters.AddWithValue("@tIn", string.IsNullOrWhiteSpace(dto.TimeIn) ? DateTime.Now.ToString("hh:mm tt") : dto.TimeIn);
            visitCmd.Parameters.AddWithValue("@tOut", (object?)dto.TimeOut ?? string.Empty);
            visitCmd.Parameters.AddWithValue("@complaint", dto.ChiefComplaint);
            visitCmd.Parameters.AddWithValue("@temp", (object?)dto.TemperatureCelsius ?? DBNull.Value);
            visitCmd.Parameters.AddWithValue("@bp", (object?)dto.BloodPressure ?? DBNull.Value);
            visitCmd.Parameters.AddWithValue("@pulse", (object?)dto.PulseRate ?? DBNull.Value);
            visitCmd.Parameters.AddWithValue("@resp", (object?)dto.RespiratoryRate ?? DBNull.Value);
            visitCmd.Parameters.AddWithValue("@o2", (object?)dto.OxygenSaturation ?? DBNull.Value);
            visitCmd.Parameters.AddWithValue("@assess", (object?)dto.PhysicalAssessment ?? DBNull.Value);
            visitCmd.Parameters.AddWithValue("@treat", (object?)dto.TreatmentGiven ?? DBNull.Value);
            visitCmd.Parameters.AddWithValue("@medId", (object?)dto.MedicineId ?? DBNull.Value);
            visitCmd.Parameters.AddWithValue("@medQty", dto.MedicineQuantity);
            visitCmd.Parameters.AddWithValue("@disp", string.IsNullOrWhiteSpace(dto.Disposition) ? "Returned to Class" : dto.Disposition);
            visitCmd.Parameters.AddWithValue("@nurse", string.IsNullOrWhiteSpace(dto.AttendingNurse) ? "Nurse Joyce Alcantara, RN" : dto.AttendingNurse);
            visitCmd.Parameters.AddWithValue("@remarks", (object?)dto.Remarks ?? DBNull.Value);

            var newVisitId = Convert.ToInt32(visitCmd.ExecuteScalar());
            transaction.Commit();

            return GetVisitById(newVisitId)!;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public bool UpdateVisitTimeout(int id, string timeOut, string disposition)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE ClinicVisits SET TimeOut = @out, Disposition = @disp WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@out", timeOut);
        cmd.Parameters.AddWithValue("@disp", disposition);
        return cmd.ExecuteNonQuery() > 0;
    }
    #endregion

    #region Transactions & Audit
    public List<StockTransaction> GetStockTransactions(int? medicineId = null, int limit = 50)
    {
        var list = new List<StockTransaction>();
        using var conn = _db.CreateConnection();
        conn.Open();

        var query = @"
            SELECT t.*, CONCAT(m.BrandName, ' (', m.Dosage, ')') as MedicineName
            FROM StockTransactions t
            JOIN Medicines m ON t.MedicineId = m.Id";

        if (medicineId.HasValue && medicineId > 0)
            query += " WHERE t.MedicineId = @mId";
        query += $" ORDER BY t.Id DESC LIMIT {limit};";

        using var cmd = conn.CreateCommand();
        cmd.CommandText = query;
        if (medicineId.HasValue && medicineId > 0)
            cmd.Parameters.AddWithValue("@mId", medicineId.Value);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(MapStockTransaction(reader));
        return list;
    }
    #endregion

    #region Dashboard Analytics
    public DashboardStats GetDashboardStats()
    {
        var stats = new DashboardStats();
        using var conn = _db.CreateConnection();
        conn.Open();

        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT COUNT(*) FROM Patients WHERE (IsArchived = 0 OR IsArchived IS NULL);";
            stats.TotalPatients = Convert.ToInt32(cmd.ExecuteScalar());
        }

        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT COUNT(*) FROM Medicines WHERE (IsArchived = 0 OR IsArchived IS NULL);";
            stats.TotalMedicines = Convert.ToInt32(cmd.ExecuteScalar());
        }

        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT COUNT(*) FROM ClinicVisits WHERE DATE(VisitDate) = CURDATE() AND (IsArchived = 0 OR IsArchived IS NULL);";
            stats.VisitsToday = Convert.ToInt32(cmd.ExecuteScalar());
        }

        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT COUNT(*) FROM ClinicVisits WHERE Disposition = 'Resting in Clinic' AND (TimeOut IS NULL OR TimeOut = '') AND (IsArchived = 0 OR IsArchived IS NULL);";
            stats.ActiveRestingPatients = Convert.ToInt32(cmd.ExecuteScalar());
        }

        var allMeds = GetAllMedicines();
        stats.LowStockCount = allMeds.Count(m => m.CurrentStock <= m.ReorderLevel);
        stats.ExpiredOrNearExpiryCount = allMeds.Count(m => (m.IsExpired || m.IsExpiringSoon) && m.CurrentStock > m.ReorderLevel);
        stats.LowStockMedicines = allMeds
            .Where(m => m.CurrentStock <= m.ReorderLevel || m.IsExpiringSoon || m.IsExpired)
            .OrderByDescending(m => m.IsExpired)
            .ThenByDescending(m => m.CurrentStock <= 0)
            .ThenBy(m => m.CurrentStock)
            .Take(10)
            .ToList();
        stats.RecentVisits = GetAllVisits().Take(6).ToList();

        // Last 7 days visit trend (MySQL - no recursive CTE needed)
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = @"
                SELECT d.d, DAYOFWEEK(d.d) - 1 AS DayOfWeek, COUNT(v.Id) AS VisitCount
                FROM (
                    SELECT CURDATE() - INTERVAL 6 DAY AS d UNION ALL
                    SELECT CURDATE() - INTERVAL 5 DAY UNION ALL
                    SELECT CURDATE() - INTERVAL 4 DAY UNION ALL
                    SELECT CURDATE() - INTERVAL 3 DAY UNION ALL
                    SELECT CURDATE() - INTERVAL 2 DAY UNION ALL
                    SELECT CURDATE() - INTERVAL 1 DAY UNION ALL
                    SELECT CURDATE()
                ) d
                LEFT JOIN ClinicVisits v ON DATE(v.VisitDate) = d.d AND (v.IsArchived = 0 OR v.IsArchived IS NULL)
                GROUP BY d.d ORDER BY d.d ASC;";

            using var reader = cmd.ExecuteReader();
            string[] dayNames = { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
            while (reader.Read())
            {
                var dtStr = reader.GetDateTime(0).ToString("yyyy-MM-dd");
                var dow = Convert.ToInt32(reader.GetValue(1));
                var count = reader.GetInt32(2);
                stats.VisitTrends.Add(new DayTrend { Date = dtStr, DayName = dayNames[dow], Count = count });
            }
        }

        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = @"
                SELECT ChiefComplaint, COUNT(*) as Count 
                FROM ClinicVisits 
                WHERE (IsArchived = 0 OR IsArchived IS NULL)
                GROUP BY ChiefComplaint 
                ORDER BY Count DESC 
                LIMIT 5;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                stats.TopComplaints.Add(new ComplaintStat
                {
                    Complaint = reader.GetString(0),
                    Count = reader.GetInt32(1)
                });
            }
        }

        return stats;
    }
    #endregion

    #region CSV Reports
    public byte[] ExportVisitsCsv()
    {
        var visits = GetAllVisits();
        var sb = new StringBuilder();
        sb.AppendLine("Visit Code,Date,Time In,Time Out,Patient ID,Patient Name,Type,Grade & Section,Chief Complaint,Temp (C),BP,Pulse,Disposition,Medicine Dispensed,Quantity,Attending Nurse");
        foreach (var v in visits)
        {
            sb.AppendLine($"\"{v.VisitCode}\",\"{v.VisitDate:yyyy-MM-dd}\",\"{v.TimeIn}\",\"{v.TimeOut}\",\"{v.PatientCode}\",\"{v.PatientName}\",\"{v.PatientType}\",\"{v.GradeAndSection}\",\"{EscapeCsv(v.ChiefComplaint)}\",\"{v.TemperatureCelsius}\",\"{v.BloodPressure}\",\"{v.PulseRate}\",\"{v.Disposition}\",\"{EscapeCsv(v.MedicineName)}\",\"{v.MedicineQuantity}\",\"{EscapeCsv(v.AttendingNurse)}\"");
        }
        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    public byte[] ExportInventoryCsv()
    {
        var medicines = GetAllMedicines();
        var sb = new StringBuilder();
        sb.AppendLine("Item Code,Brand Name,Generic Name,Category,Dosage,Form,Unit,Current Stock,Reorder Level,Status,Batch Number,Expiry Date,Storage Location,Supplier");
        foreach (var m in medicines)
        {
            sb.AppendLine($"\"{m.ItemCode}\",\"{EscapeCsv(m.BrandName)}\",\"{EscapeCsv(m.GenericName)}\",\"{m.Category}\",\"{m.Dosage}\",\"{m.DosageForm}\",\"{m.Unit}\",{m.CurrentStock},{m.ReorderLevel},\"{m.StockStatus}\",\"{m.BatchNumber}\",\"{m.ExpiryDate}\",\"{EscapeCsv(m.StorageLocation)}\",\"{EscapeCsv(m.Supplier)}\"");
        }
        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private static string EscapeCsv(string text) => text?.Replace("\"", "\"\"") ?? string.Empty;
    #endregion

    #region Helpers & Mappers
    private string GeneratePatientCode(MySqlConnection conn, string patientType)
    {
        var prefix = patientType == "Teacher" || patientType == "Staff" ? "EMP" : "STU";
        var year = DateTime.Now.Year;
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Patients WHERE PatientCode LIKE @p;";
        cmd.Parameters.AddWithValue("@p", $"{prefix}-{year}-%");
        var num = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
        return $"{prefix}-{year}-{num:D4}";
    }

    private string GenerateItemCode(MySqlConnection conn)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Medicines;";
        var num = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
        return $"MED-{num:D3}";
    }

    private string GenerateVisitCode(MySqlConnection conn, MySqlTransaction trans)
    {
        var year = DateTime.Now.Year;
        using var cmd = conn.CreateCommand();
        cmd.Transaction = trans;
        cmd.CommandText = "SELECT COUNT(*) FROM ClinicVisits WHERE VisitCode LIKE @p;";
        cmd.Parameters.AddWithValue("@p", $"VST-{year}-%");
        var num = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
        return $"VST-{year}-{num:D4}";
    }

    private static Patient MapPatient(MySqlDataReader reader)
    {
        return new Patient
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            PatientCode = reader.GetString(reader.GetOrdinal("PatientCode")),
            FullName = reader.GetString(reader.GetOrdinal("FullName")),
            PatientType = reader.GetString(reader.GetOrdinal("PatientType")),
            GradeLevel = reader.GetString(reader.GetOrdinal("GradeLevel")),
            Section = reader.GetString(reader.GetOrdinal("Section")),
            Gender = reader.GetString(reader.GetOrdinal("Gender")),
            Age = reader.GetInt32(reader.GetOrdinal("Age")),
            DateOfBirth = reader.IsDBNull(reader.GetOrdinal("DateOfBirth")) ? "" : reader.GetDateTime(reader.GetOrdinal("DateOfBirth")).ToString("yyyy-MM-dd"),
            BloodType = reader.IsDBNull(reader.GetOrdinal("BloodType")) ? "Unknown" : reader.GetString(reader.GetOrdinal("BloodType")),
            KnownAllergies = reader.IsDBNull(reader.GetOrdinal("KnownAllergies")) ? "None" : reader.GetString(reader.GetOrdinal("KnownAllergies")),
            EmergencyContactName = reader.IsDBNull(reader.GetOrdinal("EmergencyContactName")) ? "" : reader.GetString(reader.GetOrdinal("EmergencyContactName")),
            EmergencyContactPhone = reader.IsDBNull(reader.GetOrdinal("EmergencyContactPhone")) ? "" : reader.GetString(reader.GetOrdinal("EmergencyContactPhone")),
            EmergencyContactRelation = reader.IsDBNull(reader.GetOrdinal("EmergencyContactRelation")) ? "Parent" : reader.GetString(reader.GetOrdinal("EmergencyContactRelation")),
            MedicalNotes = reader.IsDBNull(reader.GetOrdinal("MedicalNotes")) ? "" : reader.GetString(reader.GetOrdinal("MedicalNotes")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
            IsArchived = HasColumn(reader, "IsArchived") && !reader.IsDBNull(reader.GetOrdinal("IsArchived")) && reader.GetInt32(reader.GetOrdinal("IsArchived")) == 1
        };
    }

    private static Medicine MapMedicine(MySqlDataReader reader)
    {
        return new Medicine
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            ItemCode = reader.GetString(reader.GetOrdinal("ItemCode")),
            BrandName = reader.GetString(reader.GetOrdinal("BrandName")),
            GenericName = reader.GetString(reader.GetOrdinal("GenericName")),
            Category = reader.GetString(reader.GetOrdinal("Category")),
            Dosage = reader.IsDBNull(reader.GetOrdinal("Dosage")) ? "" : reader.GetString(reader.GetOrdinal("Dosage")),
            DosageForm = reader.GetString(reader.GetOrdinal("DosageForm")),
            Unit = reader.GetString(reader.GetOrdinal("Unit")),
            CurrentStock = reader.GetInt32(reader.GetOrdinal("CurrentStock")),
            ReorderLevel = reader.GetInt32(reader.GetOrdinal("ReorderLevel")),
            BatchNumber = reader.IsDBNull(reader.GetOrdinal("BatchNumber")) ? "" : reader.GetString(reader.GetOrdinal("BatchNumber")),
            ExpiryDate = reader.IsDBNull(reader.GetOrdinal("ExpiryDate")) ? "" : reader.GetDateTime(reader.GetOrdinal("ExpiryDate")).ToString("yyyy-MM-dd"),
            Supplier = reader.IsDBNull(reader.GetOrdinal("Supplier")) ? "" : reader.GetString(reader.GetOrdinal("Supplier")),
            StorageLocation = reader.IsDBNull(reader.GetOrdinal("StorageLocation")) ? "" : reader.GetString(reader.GetOrdinal("StorageLocation")),
            LastUpdated = reader.GetDateTime(reader.GetOrdinal("LastUpdated")),
            IsArchived = HasColumn(reader, "IsArchived") && !reader.IsDBNull(reader.GetOrdinal("IsArchived")) && reader.GetInt32(reader.GetOrdinal("IsArchived")) == 1
        };
    }

    private static ClinicVisit MapClinicVisit(MySqlDataReader reader)
    {
        var visit = new ClinicVisit
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            VisitCode = reader.GetString(reader.GetOrdinal("VisitCode")),
            PatientId = reader.GetInt32(reader.GetOrdinal("PatientId")),
            VisitDate = reader.GetDateTime(reader.GetOrdinal("VisitDate")),
            TimeIn = reader.GetString(reader.GetOrdinal("TimeIn")),
            TimeOut = reader.IsDBNull(reader.GetOrdinal("TimeOut")) ? "" : reader.GetString(reader.GetOrdinal("TimeOut")),
            ChiefComplaint = reader.GetString(reader.GetOrdinal("ChiefComplaint")),
            TemperatureCelsius = reader.IsDBNull(reader.GetOrdinal("TemperatureCelsius")) ? null : reader.GetDouble(reader.GetOrdinal("TemperatureCelsius")),
            BloodPressure = reader.IsDBNull(reader.GetOrdinal("BloodPressure")) ? "" : reader.GetString(reader.GetOrdinal("BloodPressure")),
            PulseRate = reader.IsDBNull(reader.GetOrdinal("PulseRate")) ? null : reader.GetInt32(reader.GetOrdinal("PulseRate")),
            RespiratoryRate = reader.IsDBNull(reader.GetOrdinal("RespiratoryRate")) ? null : reader.GetInt32(reader.GetOrdinal("RespiratoryRate")),
            OxygenSaturation = reader.IsDBNull(reader.GetOrdinal("OxygenSaturation")) ? null : reader.GetInt32(reader.GetOrdinal("OxygenSaturation")),
            PhysicalAssessment = reader.IsDBNull(reader.GetOrdinal("PhysicalAssessment")) ? "" : reader.GetString(reader.GetOrdinal("PhysicalAssessment")),
            TreatmentGiven = reader.IsDBNull(reader.GetOrdinal("TreatmentGiven")) ? "" : reader.GetString(reader.GetOrdinal("TreatmentGiven")),
            MedicineId = reader.IsDBNull(reader.GetOrdinal("MedicineId")) ? null : reader.GetInt32(reader.GetOrdinal("MedicineId")),
            MedicineQuantity = reader.GetInt32(reader.GetOrdinal("MedicineQuantity")),
            Disposition = reader.GetString(reader.GetOrdinal("Disposition")),
            AttendingNurse = reader.GetString(reader.GetOrdinal("AttendingNurse")),
            Remarks = reader.IsDBNull(reader.GetOrdinal("Remarks")) ? "" : reader.GetString(reader.GetOrdinal("Remarks")),
            IsArchived = HasColumn(reader, "IsArchived") && !reader.IsDBNull(reader.GetOrdinal("IsArchived")) && reader.GetInt32(reader.GetOrdinal("IsArchived")) == 1
        };

        if (HasColumn(reader, "PatientName") && !reader.IsDBNull(reader.GetOrdinal("PatientName")))
            visit.PatientName = reader.GetString(reader.GetOrdinal("PatientName"));
        if (HasColumn(reader, "PatientCode") && !reader.IsDBNull(reader.GetOrdinal("PatientCode")))
            visit.PatientCode = reader.GetString(reader.GetOrdinal("PatientCode"));
        if (HasColumn(reader, "PatientType") && !reader.IsDBNull(reader.GetOrdinal("PatientType")))
            visit.PatientType = reader.GetString(reader.GetOrdinal("PatientType"));
        if (HasColumn(reader, "GradeAndSection") && !reader.IsDBNull(reader.GetOrdinal("GradeAndSection")))
            visit.GradeAndSection = reader.GetString(reader.GetOrdinal("GradeAndSection"));
        if (HasColumn(reader, "KnownAllergies") && !reader.IsDBNull(reader.GetOrdinal("KnownAllergies")))
            visit.KnownAllergies = reader.GetString(reader.GetOrdinal("KnownAllergies"));

        if (HasColumn(reader, "MedicineBrand") && !reader.IsDBNull(reader.GetOrdinal("MedicineBrand")))
        {
            var brand = reader.GetString(reader.GetOrdinal("MedicineBrand"));
            var dose = HasColumn(reader, "MedicineDosage") && !reader.IsDBNull(reader.GetOrdinal("MedicineDosage")) ? reader.GetString(reader.GetOrdinal("MedicineDosage")) : "";
            visit.MedicineName = string.IsNullOrWhiteSpace(dose) ? brand : $"{brand} ({dose})";
        }

        return visit;
    }

    private static StockTransaction MapStockTransaction(MySqlDataReader reader)
    {
        return new StockTransaction
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            TransactionDate = reader.GetDateTime(reader.GetOrdinal("TransactionDate")),
            MedicineId = reader.GetInt32(reader.GetOrdinal("MedicineId")),
            MedicineName = HasColumn(reader, "MedicineName") && !reader.IsDBNull(reader.GetOrdinal("MedicineName")) ? reader.GetString(reader.GetOrdinal("MedicineName")) : "",
            TransactionType = reader.GetString(reader.GetOrdinal("TransactionType")),
            Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
            BalanceAfter = reader.GetInt32(reader.GetOrdinal("BalanceAfter")),
            Reference = reader.IsDBNull(reader.GetOrdinal("Reference")) ? "" : reader.GetString(reader.GetOrdinal("Reference")),
            PerformedBy = reader.IsDBNull(reader.GetOrdinal("PerformedBy")) ? "" : reader.GetString(reader.GetOrdinal("PerformedBy")),
            Notes = reader.IsDBNull(reader.GetOrdinal("Notes")) ? "" : reader.GetString(reader.GetOrdinal("Notes"))
        };
    }

    private static bool HasColumn(MySqlDataReader reader, string columnName)
    {
        for (int i = 0; i < reader.FieldCount; i++)
        {
            if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }
    #endregion

    #region Users
    public UserAccount? Authenticate(string username, string password)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Users WHERE LOWER(Username) = LOWER(@u) AND Password = @p AND IsActive = 1 LIMIT 1;";
        cmd.Parameters.AddWithValue("@u", username.Trim());
        cmd.Parameters.AddWithValue("@p", password);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapUserAccount(reader) : null;
    }

    public List<UserAccount> GetAllUsers(string? search = null, string? roleFilter = null)
    {
        var list = new List<UserAccount>();
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        var sb = new StringBuilder("SELECT * FROM Users WHERE 1=1 ");

        if (!string.IsNullOrWhiteSpace(search))
        {
            sb.Append(" AND (Username LIKE @q OR FullName LIKE @q) ");
            cmd.Parameters.AddWithValue("@q", $"%{search.Trim()}%");
        }

        if (!string.IsNullOrWhiteSpace(roleFilter) && !roleFilter.Equals("All Roles", StringComparison.OrdinalIgnoreCase))
        {
            sb.Append(" AND Role = @role ");
            cmd.Parameters.AddWithValue("@role", roleFilter);
        }

        sb.Append(" ORDER BY FullName ASC;");
        cmd.CommandText = sb.ToString();

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(MapUserAccount(reader));
        return list;
    }

    public UserAccount? GetUserById(int id)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Users WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapUserAccount(reader) : null;
    }

    public UserAccount? GetUserByUsername(string username)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Users WHERE LOWER(Username) = LOWER(@u) LIMIT 1;";
        cmd.Parameters.AddWithValue("@u", username.Trim());

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapUserAccount(reader) : null;
    }

    public UserAccount CreateUser(UserAccount user)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Users (Username, Password, FullName, Role, IsActive, CreatedAt)
            VALUES (@u, @p, @fn, @role, @active, NOW());
            SELECT LAST_INSERT_ID();";

        cmd.Parameters.AddWithValue("@u", user.Username.Trim());
        cmd.Parameters.AddWithValue("@p", user.Password);
        cmd.Parameters.AddWithValue("@fn", user.FullName.Trim());
        cmd.Parameters.AddWithValue("@role", user.Role);
        cmd.Parameters.AddWithValue("@active", user.IsActive ? 1 : 0);

        user.Id = Convert.ToInt32(cmd.ExecuteScalar());
        return user;
    }

    public bool UpdateUser(UserAccount user)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        if (string.IsNullOrEmpty(user.Password))
        {
            cmd.CommandText = @"
                UPDATE Users
                SET Username = @u, FullName = @fn, Role = @role, IsActive = @active
                WHERE Id = @id;";
        }
        else
        {
            cmd.CommandText = @"
                UPDATE Users
                SET Username = @u, Password = @p, FullName = @fn, Role = @role, IsActive = @active
                WHERE Id = @id;";
            cmd.Parameters.AddWithValue("@p", user.Password);
        }

        cmd.Parameters.AddWithValue("@u", user.Username.Trim());
        cmd.Parameters.AddWithValue("@fn", user.FullName.Trim());
        cmd.Parameters.AddWithValue("@role", user.Role);
        cmd.Parameters.AddWithValue("@active", user.IsActive ? 1 : 0);
        cmd.Parameters.AddWithValue("@id", user.Id);

        return cmd.ExecuteNonQuery() > 0;
    }

    public bool DeleteUser(int id)
    {
        using var conn = _db.CreateConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Users WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);

        return cmd.ExecuteNonQuery() > 0;
    }

    private static UserAccount MapUserAccount(MySqlDataReader reader)
    {
        return new UserAccount
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Username = reader.GetString(reader.GetOrdinal("Username")),
            Password = reader.GetString(reader.GetOrdinal("Password")),
            FullName = reader.GetString(reader.GetOrdinal("FullName")),
            Role = reader.GetString(reader.GetOrdinal("Role")),
            IsActive = reader.GetInt32(reader.GetOrdinal("IsActive")) == 1,
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }
    #endregion
}
