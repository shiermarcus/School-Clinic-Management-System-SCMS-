using Microsoft.Data.Sqlite;

namespace SCMS_WinForms.Data;

/// <summary>
/// Manages the SQLite database connection and initializes schema + seed data.
/// Adapted from the ASP.NET Core version - DI removed for WinForms.
/// </summary>
public class ClinicDatabase
{
    private readonly string _connectionString;

    public ClinicDatabase()
    {
        var sharedDb = @"c:\Users\admin\Desktop\SCMS\clinic.db";
        var localDb = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "clinic.db");
        var dbPath = File.Exists(sharedDb) ? sharedDb : localDb;
        _connectionString = $"Data Source={dbPath};";
        InitializeDatabase();
    }

    public SqliteConnection CreateConnection()
    {
        return new SqliteConnection(_connectionString);
    }

    private void InitializeDatabase()
    {
        using var connection = CreateConnection();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Patients (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                PatientCode TEXT UNIQUE NOT NULL,
                FullName TEXT NOT NULL,
                PatientType TEXT NOT NULL DEFAULT 'Student',
                GradeLevel TEXT NOT NULL,
                Section TEXT NOT NULL,
                Gender TEXT NOT NULL,
                Age INTEGER NOT NULL,
                DateOfBirth TEXT,
                BloodType TEXT DEFAULT 'Unknown',
                KnownAllergies TEXT DEFAULT 'None',
                EmergencyContactName TEXT,
                EmergencyContactPhone TEXT,
                EmergencyContactRelation TEXT DEFAULT 'Parent',
                MedicalNotes TEXT,
                CreatedAt TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Medicines (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                ItemCode TEXT UNIQUE NOT NULL,
                BrandName TEXT NOT NULL,
                GenericName TEXT NOT NULL,
                Category TEXT NOT NULL,
                Dosage TEXT,
                DosageForm TEXT NOT NULL,
                Unit TEXT NOT NULL,
                CurrentStock INTEGER NOT NULL DEFAULT 0,
                ReorderLevel INTEGER NOT NULL DEFAULT 15,
                BatchNumber TEXT,
                ExpiryDate TEXT,
                Supplier TEXT,
                StorageLocation TEXT,
                LastUpdated TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS ClinicVisits (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                VisitCode TEXT UNIQUE NOT NULL,
                PatientId INTEGER NOT NULL,
                VisitDate TEXT NOT NULL,
                TimeIn TEXT NOT NULL,
                TimeOut TEXT,
                ChiefComplaint TEXT NOT NULL,
                TemperatureCelsius REAL,
                BloodPressure TEXT,
                PulseRate INTEGER,
                RespiratoryRate INTEGER,
                OxygenSaturation INTEGER,
                PhysicalAssessment TEXT,
                TreatmentGiven TEXT,
                MedicineId INTEGER,
                MedicineQuantity INTEGER DEFAULT 0,
                Disposition TEXT NOT NULL DEFAULT 'Returned to Class',
                AttendingNurse TEXT NOT NULL,
                Remarks TEXT,
                FOREIGN KEY (PatientId) REFERENCES Patients(Id),
                FOREIGN KEY (MedicineId) REFERENCES Medicines(Id)
            );
            CREATE TABLE IF NOT EXISTS StockTransactions (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                TransactionDate TEXT NOT NULL,
                MedicineId INTEGER NOT NULL,
                TransactionType TEXT NOT NULL,
                Quantity INTEGER NOT NULL,
                BalanceAfter INTEGER NOT NULL,
                Reference TEXT,
                PerformedBy TEXT,
                Notes TEXT,
                FOREIGN KEY (MedicineId) REFERENCES Medicines(Id)
            );
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT UNIQUE NOT NULL,
                Password TEXT NOT NULL,
                FullName TEXT NOT NULL,
                Role TEXT NOT NULL DEFAULT 'Nurse',
                IsActive INTEGER NOT NULL DEFAULT 1,
                CreatedAt TEXT NOT NULL
            );";
        cmd.ExecuteNonQuery();
        SeedInitialData(connection);
    }

    private void SeedInitialData(SqliteConnection connection)
    {
        using (var checkUser = connection.CreateCommand())
        {
            checkUser.CommandText = "SELECT COUNT(*) FROM Users;";
            var userCount = Convert.ToInt32(checkUser.ExecuteScalar());
            if (userCount == 0)
            {
                using var uCmd = connection.CreateCommand();
                uCmd.CommandText = @"INSERT INTO Users (Username, Password, FullName, Role, IsActive, CreatedAt) VALUES
('admin', 'admin123', 'Administrator', 'Admin', 1, datetime('now')),
('nurse', 'nurse123', 'Nurse Joyce Alcantara, RN', 'Nurse', 1, datetime('now'));";
                uCmd.ExecuteNonQuery();
            }
        }

        using var checkCmd = connection.CreateCommand();
        checkCmd.CommandText = "SELECT COUNT(*) FROM Patients;";
        var count = Convert.ToInt32(checkCmd.ExecuteScalar());
        if (count > 0) return;

        using var transaction = connection.BeginTransaction();
        var p = connection.CreateCommand(); p.Transaction = transaction;
        p.CommandText = @"INSERT INTO Patients (PatientCode,FullName,PatientType,GradeLevel,Section,Gender,Age,DateOfBirth,BloodType,KnownAllergies,EmergencyContactName,EmergencyContactPhone,EmergencyContactRelation,MedicalNotes,CreatedAt) VALUES
('STU-2024-0101','Sofia Isabella Cruz','Student','Grade 10','St. Thomas','Female',16,'2010-04-12','O+','None','Maria Cruz','0917-555-0192','Mother','Mild asthma, carries inhaler',datetime('now')),
('STU-2024-0102','Mateo Gabriel Santos','Student','Grade 11','STEM-A','Male',17,'2009-08-25','A+','Penicillin','Roberto Santos','0928-444-1203','Father','Penicillin allergy; skin rash reaction',datetime('now')),
('STU-2024-0103','Chloe Beatrice Reyes','Student','Grade 8','St. Therese','Female',14,'2012-02-18','B+','Peanuts, Shellfish','Elena Reyes','0919-333-8871','Mother','Carries antihistamine',datetime('now')),
('STU-2024-0104','Lucas Joaquin Rivera','Student','Grade 9','St. Francis','Male',15,'2011-11-03','O+','None','Grace Rivera','0915-777-6644','Mother','Active basketball athlete',datetime('now')),
('STU-2024-0105','Daniela Marie Fernandez','Student','Grade 12','ABM-B','Female',18,'2008-06-30','AB+','Aspirin, NSAIDs','Carlos Fernandez','0922-888-9912','Father','Gastric hyperacidity history',datetime('now')),
('STU-2024-0106','Ethan James Bautista','Student','Grade 7','St. Dominic','Male',13,'2013-09-14','A+','None','Teresa Bautista','0918-123-4567','Mother','No known chronic conditions',datetime('now')),
('EMP-2020-0012','Mr. Arthur Villanueva','Teacher','Faculty','Math Dept','Male',38,'1988-03-22','O+','None','Corazon Villanueva','0920-999-3311','Spouse','History of mild hypertension',datetime('now')),
('EMP-2019-0005','Ms. Patricia Nicole Lim','Teacher','Faculty','English Dept','Female',29,'1997-12-05','B+','None','Antonio Lim','0917-888-2233','Father','Migraine prone',datetime('now')),
('STU-2024-0107','Marcus Sean Ocampo','Student','Grade 10','St. Thomas','Male',16,'2010-01-20','O-','Sulfa drugs','Leah Ocampo','0927-111-9988','Mother','Allergic to sulfonamides',datetime('now')),
('STU-2024-0108','Andrea Nicole Ramos','Student','Grade 11','HUMSS-A','Female',17,'2009-07-09','A+','None','Victor Ramos','0916-222-3344','Father','Dysmenorrhea history',datetime('now'));";
        p.ExecuteNonQuery();

        var m = connection.CreateCommand(); m.Transaction = transaction;
        m.CommandText = @"INSERT INTO Medicines (ItemCode,BrandName,GenericName,Category,Dosage,DosageForm,Unit,CurrentStock,ReorderLevel,BatchNumber,ExpiryDate,Supplier,StorageLocation,LastUpdated) VALUES
('MED-001','Biogesic','Paracetamol','Analgesic / Antipyretic','500mg','Tablet','pcs',120,30,'BTC-2025-01','2027-08-30','United Laboratories','Cabinet A - Shelf 1',datetime('now')),
('MED-002','Ponstan','Mefenamic Acid','Analgesic / NSAID','250mg','Capsule','pcs',45,20,'PON-8821','2027-05-15','Pfizer Pharma','Cabinet A - Shelf 2',datetime('now')),
('MED-003','Allerkid / Virlix','Cetirizine HCl','Antihistamine','10mg','Tablet','pcs',60,20,'CET-4091','2027-11-20','Unilab Consumer','Cabinet B - Shelf 1',datetime('now')),
('MED-004','Kremil-S','Aluminum / Magnesium Hydroxide','Antacid','Standard','Chewable Tablet','pcs',8,25,'KRM-9902','2026-12-31','United Laboratories','Cabinet A - Shelf 3',datetime('now')),
('MED-005','Hydrite','Oral Rehydration Salts (ORS)','Oral Rehydration','200ml Sachet','Powder Sachet','pcs',35,15,'HYD-1102','2027-04-10','Pascual Labs','Cabinet B - Shelf 2',datetime('now')),
('MED-006','Betadine','Povidone Iodine 10%','Antiseptic','60ml','Liquid Bottle','bottles',12,5,'BET-7721','2028-01-15','Mundipharma','First Aid Station 1',datetime('now')),
('MED-007','Mediplast Gauze','Sterile Gauze Pad (4x4)','First Aid','4in x 4in','Sterile Pad','pcs',75,25,'GZ-3320','2029-01-01','Phil Medical Supply','First Aid Station 2',datetime('now')),
('MED-008','Band-Aid Tough Strips','Adhesive Bandages','First Aid','Standard','Adhesive Strip','pcs',180,50,'BA-9912','2029-06-30','J&J Philippines','First Aid Station 1',datetime('now')),
('MED-009','Green Cross 70%','Isopropyl Alcohol','Antiseptic','500ml','Liquid Bottle','bottles',4,10,'ALC-2201','2027-09-01','Green Cross Inc.','Sink Counter',datetime('now')),
('MED-010','Flanax','Naproxen Sodium','Analgesic / Anti-inflammatory','275mg','Tablet','pcs',0,15,'FLX-0044','2026-10-15','Roche Consumer','Cabinet A - Shelf 2',datetime('now')),
('MED-011','Silver Sulfadiazine','Silver Sulfadiazine 1%','Burn Care / Antibacterial','20g','Ointment Tube','tubes',6,5,'SSD-5512','2026-11-30','Bayer Health','First Aid Station 2',datetime('now')),
('MED-012','Buscopan','Hyoscine N-butylbromide','Antispasmodic','10mg','Tablet','pcs',14,15,'BSC-8809','2027-03-20','Sanofi Pharma','Cabinet A - Shelf 1',datetime('now'));";
        m.ExecuteNonQuery();

        var t = connection.CreateCommand(); t.Transaction = transaction;
        t.CommandText = @"INSERT INTO StockTransactions (TransactionDate,MedicineId,TransactionType,Quantity,BalanceAfter,Reference,PerformedBy,Notes) VALUES
(datetime('now','-5 days'),1,'Stock-In',150,150,'PO-2026-001','Nurse Joyce Alcantara, RN','Initial semester clinic restocking'),
(datetime('now','-5 days'),2,'Stock-In',50,50,'PO-2026-001','Nurse Joyce Alcantara, RN','Initial semester clinic restocking'),
(datetime('now','-5 days'),3,'Stock-In',65,65,'PO-2026-001','Nurse Joyce Alcantara, RN','Initial semester clinic restocking'),
(datetime('now','-5 days'),4,'Stock-In',20,20,'PO-2026-001','Nurse Joyce Alcantara, RN','Initial semester clinic restocking'),
(datetime('now','-5 days'),5,'Stock-In',40,40,'PO-2026-001','Nurse Joyce Alcantara, RN','Initial semester clinic restocking'),
(datetime('now','-5 days'),8,'Stock-In',200,200,'PO-2026-001','Nurse Joyce Alcantara, RN','First aid boxes refill');";
        t.ExecuteNonQuery();

        var v = connection.CreateCommand(); v.Transaction = transaction;
        v.CommandText = @"INSERT INTO ClinicVisits (VisitCode,PatientId,VisitDate,TimeIn,TimeOut,ChiefComplaint,TemperatureCelsius,BloodPressure,PulseRate,RespiratoryRate,OxygenSaturation,PhysicalAssessment,TreatmentGiven,MedicineId,MedicineQuantity,Disposition,AttendingNurse,Remarks) VALUES
('VST-2026-0001',1,datetime('now','-2 days'),'08:30 AM','09:15 AM','Headache & Mild Dizziness',37.4,'110/70',82,18,99,'Alert, slightly pale.','Cold compress, bed rest.',1,1,'Returned to Class','Nurse Joyce Alcantara, RN','Advised hydration.'),
('VST-2026-0002',2,datetime('now','-2 days'),'10:15 AM','10:45 AM','Allergic rhinitis',36.8,'115/75',76,16,98,'Sneezing, nasal discharge.','Cetirizine given.',3,1,'Returned to Class','Nurse Joyce Alcantara, RN','Penicillin allergy noted.'),
('VST-2026-0003',4,datetime('now','-1 days'),'09:00 AM','09:40 AM','Abrasion on right knee',36.7,'120/80',88,18,98,'Superficial abrasion.','Cleansed with Betadine.',8,2,'Returned to Class','Nurse Joyce Alcantara, RN','Keep wound dry.'),
('VST-2026-0004',5,datetime('now','-1 days'),'01:15 PM','02:00 PM','Epigastric Pain / Acid Reflux',36.6,'105/70',80,17,99,'Mild tenderness.','Antacid administered.',4,1,'Returned to Class','Nurse Joyce Alcantara, RN','Dietary advice given.'),
('VST-2026-0005',7,datetime('now','-1 days'),'02:30 PM','03:10 PM','Elevated BP & Headache',36.9,'145/95',86,19,97,'Stage 1 hypertension.','30 min rest, Paracetamol.',1,1,'Returned to Class','Nurse Joyce Alcantara, RN','Referred to cardiologist.'),
('VST-2026-0006',3,datetime('now'),'08:45 AM','09:30 AM','High Fever',38.8,'100/65',104,22,97,'Flushed, shivering.','Tepid sponge, Paracetamol.',1,1,'Sent Home','Nurse Joyce Alcantara, RN','Mother arrived 09:30 AM.'),
('VST-2026-0007',8,datetime('now'),'10:00 AM','','Dysmenorrhea',36.7,'110/75',78,16,99,'Abdominal cramping.','Hot compress, Mefenamic Acid.',2,1,'Bed Rest in Clinic','Nurse Joyce Alcantara, RN','Bed rest until 11:30 AM.');";
        v.ExecuteNonQuery();
        transaction.Commit();
    }
}

