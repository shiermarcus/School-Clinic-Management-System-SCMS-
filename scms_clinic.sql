-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Sep 18, 2026 at 02:32 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `scms_clinic`
--

-- --------------------------------------------------------

--
-- Table structure for table `clinicvisits`
--

CREATE TABLE `clinicvisits` (
  `Id` int(11) NOT NULL,
  `VisitCode` varchar(50) NOT NULL,
  `PatientId` int(11) NOT NULL,
  `VisitDate` datetime NOT NULL,
  `TimeIn` varchar(20) NOT NULL,
  `TimeOut` varchar(20) DEFAULT NULL,
  `ChiefComplaint` text NOT NULL,
  `TemperatureCelsius` decimal(4,1) DEFAULT NULL,
  `BloodPressure` varchar(20) DEFAULT NULL,
  `PulseRate` int(11) DEFAULT NULL,
  `RespiratoryRate` int(11) DEFAULT NULL,
  `OxygenSaturation` int(11) DEFAULT NULL,
  `PhysicalAssessment` text DEFAULT NULL,
  `TreatmentGiven` text DEFAULT NULL,
  `MedicineId` int(11) DEFAULT NULL,
  `MedicineQuantity` int(11) DEFAULT 0,
  `Disposition` varchar(100) NOT NULL DEFAULT 'Returned to Class',
  `AttendingNurse` varchar(150) NOT NULL,
  `Remarks` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `clinicvisits`
--

INSERT INTO `clinicvisits` (`Id`, `VisitCode`, `PatientId`, `VisitDate`, `TimeIn`, `TimeOut`, `ChiefComplaint`, `TemperatureCelsius`, `BloodPressure`, `PulseRate`, `RespiratoryRate`, `OxygenSaturation`, `PhysicalAssessment`, `TreatmentGiven`, `MedicineId`, `MedicineQuantity`, `Disposition`, `AttendingNurse`, `Remarks`) VALUES
(1, 'VST-2026-0001', 1, '2026-09-16 20:10:33', '08:30 AM', '09:15 AM', 'Headache & Mild Dizziness', 37.4, '110/70', 82, 18, 99, 'Alert, slightly pale.', 'Cold compress, bed rest.', 1, 1, 'Returned to Class', 'Nurse Joyce Alcantara, RN', 'Advised hydration.'),
(2, 'VST-2026-0002', 2, '2026-09-16 20:10:33', '10:15 AM', '10:45 AM', 'Allergic rhinitis', 36.8, '115/75', 76, 16, 98, 'Sneezing, nasal discharge.', 'Cetirizine given.', 3, 1, 'Returned to Class', 'Nurse Joyce Alcantara, RN', 'Penicillin allergy noted.'),
(3, 'VST-2026-0003', 4, '2026-09-17 20:10:33', '09:00 AM', '09:40 AM', 'Abrasion on right knee', 36.7, '120/80', 88, 18, 98, 'Superficial abrasion.', 'Cleansed with Betadine.', 8, 2, 'Returned to Class', 'Nurse Joyce Alcantara, RN', 'Keep wound dry.'),
(4, 'VST-2026-0004', 5, '2026-09-17 20:10:33', '01:15 PM', '02:00 PM', 'Epigastric Pain / Acid Reflux', 36.6, '105/70', 80, 17, 99, 'Mild tenderness.', 'Antacid administered.', 4, 1, 'Returned to Class', 'Nurse Joyce Alcantara, RN', 'Dietary advice given.'),
(5, 'VST-2026-0005', 7, '2026-09-17 20:10:33', '02:30 PM', '03:10 PM', 'Elevated BP & Headache', 36.9, '145/95', 86, 19, 97, 'Stage 1 hypertension.', '30 min rest, Paracetamol.', 1, 1, 'Returned to Class', 'Nurse Joyce Alcantara, RN', 'Referred to cardiologist.'),
(6, 'VST-2026-0006', 3, '2026-09-18 20:10:33', '08:45 AM', '09:30 AM', 'High Fever', 38.8, '100/65', 104, 22, 97, 'Flushed, shivering.', 'Tepid sponge, Paracetamol.', 1, 1, 'Sent Home', 'Nurse Joyce Alcantara, RN', 'Mother arrived 09:30 AM.'),
(7, 'VST-2026-0007', 8, '2026-09-18 20:10:33', '10:00 AM', '', 'Dysmenorrhea', 36.7, '110/75', 78, 16, 99, 'Abdominal cramping.', 'Hot compress, Mefenamic Acid.', 2, 1, 'Bed Rest in Clinic', 'Nurse Joyce Alcantara, RN', 'Bed rest until 11:30 AM.');

-- --------------------------------------------------------

--
-- Table structure for table `medicines`
--

CREATE TABLE `medicines` (
  `Id` int(11) NOT NULL,
  `ItemCode` varchar(50) NOT NULL,
  `BrandName` varchar(150) NOT NULL,
  `GenericName` varchar(150) NOT NULL,
  `Category` varchar(100) NOT NULL,
  `Dosage` varchar(100) DEFAULT NULL,
  `DosageForm` varchar(100) NOT NULL,
  `Unit` varchar(50) NOT NULL,
  `CurrentStock` int(11) NOT NULL DEFAULT 0,
  `ReorderLevel` int(11) NOT NULL DEFAULT 15,
  `BatchNumber` varchar(100) DEFAULT NULL,
  `ExpiryDate` date DEFAULT NULL,
  `Supplier` varchar(150) DEFAULT NULL,
  `StorageLocation` varchar(150) DEFAULT NULL,
  `LastUpdated` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `medicines`
--

INSERT INTO `medicines` (`Id`, `ItemCode`, `BrandName`, `GenericName`, `Category`, `Dosage`, `DosageForm`, `Unit`, `CurrentStock`, `ReorderLevel`, `BatchNumber`, `ExpiryDate`, `Supplier`, `StorageLocation`, `LastUpdated`) VALUES
(1, 'MED-001', 'Biogesic', 'Paracetamol', 'Analgesic / Antipyretic', '500mg', 'Tablet', 'pcs', 120, 30, 'BTC-2025-01', '2027-08-30', 'United Laboratories', 'Cabinet A - Shelf 1', '2026-09-18 20:10:33'),
(2, 'MED-002', 'Ponstan', 'Mefenamic Acid', 'Analgesic / NSAID', '250mg', 'Capsule', 'pcs', 45, 20, 'PON-8821', '2027-05-15', 'Pfizer Pharma', 'Cabinet A - Shelf 2', '2026-09-18 20:10:33'),
(3, 'MED-003', 'Allerkid / Virlix', 'Cetirizine HCl', 'Antihistamine', '10mg', 'Tablet', 'pcs', 60, 20, 'CET-4091', '2027-11-20', 'Unilab Consumer', 'Cabinet B - Shelf 1', '2026-09-18 20:10:33'),
(4, 'MED-004', 'Kremil-S', 'Aluminum / Magnesium Hydroxide', 'Antacid', 'Standard', 'Chewable Tablet', 'pcs', 8, 25, 'KRM-9902', '2026-12-31', 'United Laboratories', 'Cabinet A - Shelf 3', '2026-09-18 20:10:33'),
(5, 'MED-005', 'Hydrite', 'Oral Rehydration Salts (ORS)', 'Oral Rehydration', '200ml Sachet', 'Powder Sachet', 'pcs', 35, 15, 'HYD-1102', '2027-04-10', 'Pascual Labs', 'Cabinet B - Shelf 2', '2026-09-18 20:10:33'),
(6, 'MED-006', 'Betadine', 'Povidone Iodine 10%', 'Antiseptic', '60ml', 'Liquid Bottle', 'bottles', 12, 5, 'BET-7721', '2028-01-15', 'Mundipharma', 'First Aid Station 1', '2026-09-18 20:10:33'),
(7, 'MED-007', 'Mediplast Gauze', 'Sterile Gauze Pad (4x4)', 'First Aid', '4in x 4in', 'Sterile Pad', 'pcs', 75, 25, 'GZ-3320', '2029-01-01', 'Phil Medical Supply', 'First Aid Station 2', '2026-09-18 20:10:33'),
(8, 'MED-008', 'Band-Aid Tough Strips', 'Adhesive Bandages', 'First Aid', 'Standard', 'Adhesive Strip', 'pcs', 180, 50, 'BA-9912', '2029-06-30', 'J&J Philippines', 'First Aid Station 1', '2026-09-18 20:10:33'),
(9, 'MED-009', 'Green Cross 70%', 'Isopropyl Alcohol', 'Antiseptic', '500ml', 'Liquid Bottle', 'bottles', 4, 10, 'ALC-2201', '2027-09-01', 'Green Cross Inc.', 'Sink Counter', '2026-09-18 20:10:33'),
(10, 'MED-010', 'Flanax', 'Naproxen Sodium', 'Analgesic / Anti-inflammatory', '275mg', 'Tablet', 'pcs', 0, 15, 'FLX-0044', '2026-10-15', 'Roche Consumer', 'Cabinet A - Shelf 2', '2026-09-18 20:10:33'),
(11, 'MED-011', 'Silver Sulfadiazine', 'Silver Sulfadiazine 1%', 'Burn Care / Antibacterial', '20g', 'Ointment Tube', 'tubes', 6, 5, 'SSD-5512', '2026-11-30', 'Bayer Health', 'First Aid Station 2', '2026-09-18 20:10:33'),
(12, 'MED-012', 'Buscopan', 'Hyoscine N-butylbromide', 'Antispasmodic', '10mg', 'Tablet', 'pcs', 14, 15, 'BSC-8809', '2027-03-20', 'Sanofi Pharma', 'Cabinet A - Shelf 1', '2026-09-18 20:10:33');

-- --------------------------------------------------------

--
-- Table structure for table `patients`
--

CREATE TABLE `patients` (
  `Id` int(11) NOT NULL,
  `PatientCode` varchar(50) NOT NULL,
  `FullName` varchar(150) NOT NULL,
  `PatientType` varchar(50) NOT NULL DEFAULT 'Student',
  `GradeLevel` varchar(50) NOT NULL,
  `Section` varchar(100) NOT NULL,
  `Gender` varchar(20) NOT NULL,
  `Age` int(11) NOT NULL,
  `DateOfBirth` date DEFAULT NULL,
  `BloodType` varchar(10) DEFAULT 'Unknown',
  `KnownAllergies` text DEFAULT 'None',
  `EmergencyContactName` varchar(100) DEFAULT NULL,
  `EmergencyContactPhone` varchar(30) DEFAULT NULL,
  `EmergencyContactRelation` varchar(50) DEFAULT 'Parent',
  `MedicalNotes` text DEFAULT NULL,
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `patients`
--

INSERT INTO `patients` (`Id`, `PatientCode`, `FullName`, `PatientType`, `GradeLevel`, `Section`, `Gender`, `Age`, `DateOfBirth`, `BloodType`, `KnownAllergies`, `EmergencyContactName`, `EmergencyContactPhone`, `EmergencyContactRelation`, `MedicalNotes`, `CreatedAt`) VALUES
(1, 'STU-2024-0101', 'Sofia Isabella Cruz', 'Student', 'Grade 10', 'St. Thomas', 'Female', 16, '2010-04-12', 'O+', 'None', 'Maria Cruz', '0917-555-0192', 'Mother', 'Mild asthma, carries inhaler', '2026-09-18 20:10:33'),
(2, 'STU-2024-0102', 'Mateo Gabriel Santos', 'Student', 'Grade 11', 'STEM-A', 'Male', 17, '2009-08-25', 'A+', 'Penicillin', 'Roberto Santos', '0928-444-1203', 'Father', 'Penicillin allergy; skin rash reaction', '2026-09-18 20:10:33'),
(3, 'STU-2024-0103', 'Chloe Beatrice Reyes', 'Student', 'Grade 8', 'St. Therese', 'Female', 14, '2012-02-18', 'B+', 'Peanuts, Shellfish', 'Elena Reyes', '0919-333-8871', 'Mother', 'Carries antihistamine', '2026-09-18 20:10:33'),
(4, 'STU-2024-0104', 'Lucas Joaquin Rivera', 'Student', 'Grade 9', 'St. Francis', 'Male', 15, '2011-11-03', 'O+', 'None', 'Grace Rivera', '0915-777-6644', 'Mother', 'Active basketball athlete', '2026-09-18 20:10:33'),
(5, 'STU-2024-0105', 'Daniela Marie Fernandez', 'Student', 'Grade 12', 'ABM-B', 'Female', 18, '2008-06-30', 'AB+', 'Aspirin, NSAIDs', 'Carlos Fernandez', '0922-888-9912', 'Father', 'Gastric hyperacidity history', '2026-09-18 20:10:33'),
(6, 'STU-2024-0106', 'Ethan James Bautista', 'Student', 'Grade 7', 'St. Dominic', 'Male', 13, '2013-09-14', 'A+', 'None', 'Teresa Bautista', '0918-123-4567', 'Mother', 'No known chronic conditions', '2026-09-18 20:10:33'),
(7, 'EMP-2020-0012', 'Mr. Arthur Villanueva', 'Teacher', 'Faculty', 'Math Dept', 'Male', 38, '1988-03-22', 'O+', 'None', 'Corazon Villanueva', '0920-999-3311', 'Spouse', 'History of mild hypertension', '2026-09-18 20:10:33'),
(8, 'EMP-2019-0005', 'Ms. Patricia Nicole Lim', 'Teacher', 'Faculty', 'English Dept', 'Female', 29, '1997-12-05', 'B+', 'None', 'Antonio Lim', '0917-888-2233', 'Father', 'Migraine prone', '2026-09-18 20:10:33'),
(9, 'STU-2024-0107', 'Marcus Sean Ocampo', 'Student', 'Grade 10', 'St. Thomas', 'Male', 16, '2010-01-20', 'O-', 'Sulfa drugs', 'Leah Ocampo', '0927-111-9988', 'Mother', 'Allergic to sulfonamides', '2026-09-18 20:10:33'),
(10, 'STU-2024-0108', 'Andrea Nicole Ramos', 'Student', 'Grade 11', 'HUMSS-A', 'Female', 17, '2009-07-09', 'A+', 'None', 'Victor Ramos', '0916-222-3344', 'Father', 'Dysmenorrhea history', '2026-09-18 20:10:33'),
(11, '123-123123', 'Mark', 'Student', 'SCS', 'BSIT 1-1', 'Male', 20, '2002-12-30', 'O-', 'None', '', '', 'Parent', 'sakit sa mata', '2026-09-18 20:27:02');

-- --------------------------------------------------------

--
-- Table structure for table `stocktransactions`
--

CREATE TABLE `stocktransactions` (
  `Id` int(11) NOT NULL,
  `TransactionDate` datetime NOT NULL DEFAULT current_timestamp(),
  `MedicineId` int(11) NOT NULL,
  `TransactionType` varchar(50) NOT NULL,
  `Quantity` int(11) NOT NULL,
  `BalanceAfter` int(11) NOT NULL,
  `Reference` varchar(100) DEFAULT NULL,
  `PerformedBy` varchar(150) DEFAULT NULL,
  `Notes` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `stocktransactions`
--

INSERT INTO `stocktransactions` (`Id`, `TransactionDate`, `MedicineId`, `TransactionType`, `Quantity`, `BalanceAfter`, `Reference`, `PerformedBy`, `Notes`) VALUES
(1, '2026-09-13 20:10:33', 1, 'Stock-In', 150, 150, 'PO-2026-001', 'Nurse Joyce Alcantara, RN', 'Initial semester clinic restocking'),
(2, '2026-09-13 20:10:33', 2, 'Stock-In', 50, 50, 'PO-2026-001', 'Nurse Joyce Alcantara, RN', 'Initial semester clinic restocking'),
(3, '2026-09-13 20:10:33', 3, 'Stock-In', 65, 65, 'PO-2026-001', 'Nurse Joyce Alcantara, RN', 'Initial semester clinic restocking'),
(4, '2026-09-13 20:10:33', 4, 'Stock-In', 20, 20, 'PO-2026-001', 'Nurse Joyce Alcantara, RN', 'Initial semester clinic restocking'),
(5, '2026-09-13 20:10:33', 5, 'Stock-In', 40, 40, 'PO-2026-001', 'Nurse Joyce Alcantara, RN', 'Initial semester clinic restocking'),
(6, '2026-09-13 20:10:33', 8, 'Stock-In', 200, 200, 'PO-2026-001', 'Nurse Joyce Alcantara, RN', 'First aid boxes refill');

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `Id` int(11) NOT NULL,
  `Username` varchar(100) NOT NULL,
  `Password` varchar(255) NOT NULL,
  `FullName` varchar(150) NOT NULL,
  `Role` varchar(50) NOT NULL DEFAULT 'Nurse',
  `IsActive` tinyint(1) NOT NULL DEFAULT 1,
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`Id`, `Username`, `Password`, `FullName`, `Role`, `IsActive`, `CreatedAt`) VALUES
(1, 'admin', 'admin123', 'Administrator', 'Admin', 1, '2026-09-18 20:10:33'),
(2, 'nurse', 'nurse123', 'Nurse Joyce Alcantara, RN', 'Nurse', 1, '2026-09-18 20:10:33');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `clinicvisits`
--
ALTER TABLE `clinicvisits`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `VisitCode` (`VisitCode`),
  ADD KEY `PatientId` (`PatientId`),
  ADD KEY `MedicineId` (`MedicineId`);

--
-- Indexes for table `medicines`
--
ALTER TABLE `medicines`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `ItemCode` (`ItemCode`);

--
-- Indexes for table `patients`
--
ALTER TABLE `patients`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `PatientCode` (`PatientCode`);

--
-- Indexes for table `stocktransactions`
--
ALTER TABLE `stocktransactions`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `MedicineId` (`MedicineId`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `Username` (`Username`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `clinicvisits`
--
ALTER TABLE `clinicvisits`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT for table `medicines`
--
ALTER TABLE `medicines`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=13;

--
-- AUTO_INCREMENT for table `patients`
--
ALTER TABLE `patients`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=12;

--
-- AUTO_INCREMENT for table `stocktransactions`
--
ALTER TABLE `stocktransactions`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `clinicvisits`
--
ALTER TABLE `clinicvisits`
  ADD CONSTRAINT `clinicvisits_ibfk_1` FOREIGN KEY (`PatientId`) REFERENCES `patients` (`Id`),
  ADD CONSTRAINT `clinicvisits_ibfk_2` FOREIGN KEY (`MedicineId`) REFERENCES `medicines` (`Id`) ON DELETE SET NULL;

--
-- Constraints for table `stocktransactions`
--
ALTER TABLE `stocktransactions`
  ADD CONSTRAINT `stocktransactions_ibfk_1` FOREIGN KEY (`MedicineId`) REFERENCES `medicines` (`Id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
