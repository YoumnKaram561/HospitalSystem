using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using HospitalSystem.Models;
using HospitalSystem.Repositories;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class Program
    {
        private static readonly PatientRepository _patientRepo = new PatientRepository();
        private static readonly DoctorRepository _doctorRepo = new DoctorRepository();
        private static readonly AppointmentRepository _appointmentRepo = new AppointmentRepository();
        private static readonly MedicalRecordRepository _recordRepo = new MedicalRecordRepository();
        private static readonly string dataFilePath = "hospital_data.json";

        public static void Main(string[] args)
        {
            LoadData();

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n--- Hospital Management System ---");
                Console.WriteLine("1.  Register Patient");
                Console.WriteLine("2.  Add Doctor");
                Console.WriteLine("3.  Schedule Appointment");
                Console.WriteLine("4.  Record Medical Visit");
                Console.WriteLine("5.  View Patient Details");
                Console.WriteLine("6.  View Doctor's Appointments");
                Console.WriteLine("7.  View Patient's Medical History");
                Console.WriteLine("8.  Save Data");
                Console.WriteLine("9.  Load Data");
                Console.WriteLine("10. Export Patients List to CSV");
                Console.WriteLine("11. Exit");
                Console.Write("Select an option: ");

                switch (Console.ReadLine())
                {
                    case "1": RegisterPatient(); break;
                    case "2": AddDoctor(); break;
                    case "3": ScheduleAppointment(); break;
                    case "4": RecordMedicalVisit(); break;
                    case "5": ViewPatientDetails(); break;
                    case "6": ViewDoctorAppointments(); break;
                    case "7": ViewPatientHistory(); break;
                    case "8": SaveData(); break;
                    case "9": LoadData(); break;
                    case "10": ExportPatientsToCsv(); break;
                    case "11": exit = true; break;
                    default: Console.WriteLine("Invalid option. Please try again."); break;
                }
            }
        }

        
        private static void RegisterPatient()
        {
            try
            {
                Console.Write("Enter patient name: ");
                var name = Console.ReadLine();
                Console.Write("Enter contact number: ");
                var contact = Console.ReadLine();
                Console.Write("Enter date of birth (YYYY-MM-DD): ");
                var dob = Convert.ToDateTime(Console.ReadLine());
                Console.Write("Enter blood type: ");
                var bloodType = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(contact))
                {
                    Console.WriteLine("Error: Name and contact number cannot be empty.");
                    return;
                }

                _patientRepo.Add(new Patient { Name = name, ContactNumber = contact, DateOfBirth = dob, BloodType = bloodType });
                Console.WriteLine("=> Patient registered successfully.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid date format. Please use YYYY-MM-DD.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        private static void AddDoctor()
        {
            try
            {
                Console.Write("Enter doctor name: ");
                var name = Console.ReadLine();
                Console.Write("Enter contact number: ");
                var contact = Console.ReadLine();
                Console.Write("Enter specialization: ");
                var specialization = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(specialization))
                {
                    Console.WriteLine("Error: Name and specialization cannot be empty.");
                    return;
                }

                _doctorRepo.Add(new Doctor { Name = name, ContactNumber = contact, Specialization = specialization });
                Console.WriteLine("=> Doctor added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        private static void ScheduleAppointment()
        {
            try
            {
                Console.WriteLine("\n--- Available Patients ---");
                var patients = _patientRepo.GetAll();
                if (!patients.Any()) { Console.WriteLine("No patients available. Please register a patient first."); return; }
                patients.ForEach(p => Console.WriteLine($"ID: {p.Id}, Name: {p.Name}"));
                Console.Write("Enter Patient ID: ");
                var patientId = Convert.ToInt32(Console.ReadLine());
                if (_patientRepo.GetById(patientId) == null) { Console.WriteLine("Invalid Patient ID."); return; }


                Console.WriteLine("\n--- Available Doctors ---");
                var doctors = _doctorRepo.GetAll();
                if (!doctors.Any()) { Console.WriteLine("No doctors available. Please add a doctor first."); return; }
                doctors.ForEach(d => Console.WriteLine($"ID: {d.Id}, Name: {d.Name}, Specialization: {d.Specialization}"));
                Console.Write("Enter Doctor ID: ");
                var doctorId = Convert.ToInt32(Console.ReadLine());
                if (_doctorRepo.GetById(doctorId) == null) { Console.WriteLine("Invalid Doctor ID."); return; }

                Console.Write("Enter appointment date (YYYY-MM-DD HH:mm): ");
                var appDate = Convert.ToDateTime(Console.ReadLine());

                _appointmentRepo.Add(new Appointment { PatientId = patientId, DoctorId = doctorId, AppointmentDate = appDate });
                Console.WriteLine("=> Appointment scheduled successfully.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid ID or date format.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        private static void RecordMedicalVisit()
        {
            try
            {
                Console.WriteLine("\n--- Pending Appointments (not yet recorded) ---");
                var pendingAppointments = _appointmentRepo.GetAll().Where(a => !a.IsCompleted).ToList();
                if (!pendingAppointments.Any())
                {
                    Console.WriteLine("No pending appointments found.");
                    return;
                }

                pendingAppointments.ForEach(a => {
                    var patient = _patientRepo.GetById(a.PatientId);
                    var doctor = _doctorRepo.GetById(a.DoctorId);
                    Console.WriteLine($"ID: {a.Id}, Date: {a.AppointmentDate}, Patient: {patient?.Name}, Doctor: {doctor?.Name}");
                });

                Console.Write("Enter Appointment ID to record details for: ");
                var appointmentId = Convert.ToInt32(Console.ReadLine());

                var appointment = _appointmentRepo.GetById(appointmentId);
                if (appointment == null || appointment.IsCompleted)
                {
                    Console.WriteLine("Error: Invalid or already completed appointment ID.");
                    return;
                }

                Console.Write("Enter diagnosis: ");
                var diagnosis = Console.ReadLine();
                Console.Write("Enter prescription: ");
                var prescription = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(diagnosis))
                {
                    Console.WriteLine("Error: Diagnosis cannot be empty.");
                    return;
                }

                _recordRepo.Add(new MedicalRecord { AppointmentId = appointmentId, Diagnosis = diagnosis, Prescription = prescription });
                appointment.IsCompleted = true; // Mark as completed
                Console.WriteLine("=> Medical record added successfully.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid ID format. Please enter a number.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        private static void ViewPatientDetails()
        {
            Console.WriteLine("\n--- Patient List ---");
            var patients = _patientRepo.GetAll();
            if (!patients.Any())
            {
                Console.WriteLine("No patients registered yet.");
                return;
            }
            patients.ForEach(p => Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, DOB: {p.DateOfBirth.ToShortDateString()}, Blood Type: {p.BloodType}, Contact: {p.ContactNumber}"));
        }

        private static void ViewDoctorAppointments()
        {
            try
            {
                Console.WriteLine("\n--- Available Doctors ---");
                var doctors = _doctorRepo.GetAll();
                if (!doctors.Any()) { Console.WriteLine("No doctors available."); return; }
                doctors.ForEach(d => Console.WriteLine($"ID: {d.Id}, Name: {d.Name}"));
                Console.Write("Enter Doctor ID to view appointments: ");
                var doctorId = Convert.ToInt32(Console.ReadLine());

                var doctor = _doctorRepo.GetById(doctorId);
                if (doctor == null) { Console.WriteLine("Invalid Doctor ID."); return; }

                var appointments = _appointmentRepo.GetAll().Where(a => a.DoctorId == doctorId).ToList();
                if (!appointments.Any())
                {
                    Console.WriteLine($"No appointments found for Dr. {doctor.Name}.");
                    return;
                }

                Console.WriteLine($"\n--- Appointments for Dr. {doctor.Name} ---");
                foreach (var app in appointments.OrderBy(a => a.AppointmentDate))
                {
                    var patient = _patientRepo.GetById(app.PatientId);
                    Console.WriteLine($"ID: {app.Id}, Date: {app.AppointmentDate}, Patient: {patient?.Name}");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid ID format. Please enter a number.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        private static void ViewPatientHistory()
        {
            try
            {
                Console.WriteLine("\n--- Available Patients ---");
                var patients = _patientRepo.GetAll();
                if (!patients.Any()) { Console.WriteLine("No patients available."); return; }
                patients.ForEach(p => Console.WriteLine($"ID: {p.Id}, Name: {p.Name}"));
                Console.Write("Enter Patient ID to view medical history: ");
                var patientId = Convert.ToInt32(Console.ReadLine());

                var patient = _patientRepo.GetById(patientId);
                if (patient == null) { Console.WriteLine("Invalid Patient ID."); return; }

                var patientAppointments = _appointmentRepo.GetAll()
                    .Where(a => a.PatientId == patientId && a.IsCompleted)
                    .Select(a => a.Id).ToList();

                var medicalRecords = _recordRepo.GetAll()
                    .Where(r => patientAppointments.Contains(r.AppointmentId)).ToList();

                if (!medicalRecords.Any())
                {
                    Console.WriteLine($"No medical history found for patient '{patient.Name}'.");
                    return;
                }

                Console.WriteLine($"\n--- Medical History for {patient.Name} ---");
                foreach (var record in medicalRecords)
                {
                    var appointment = _appointmentRepo.GetById(record.AppointmentId);
                    var doctor = _doctorRepo.GetById(appointment?.DoctorId ?? 0);
                    Console.WriteLine($"------------------------------------");
                    Console.WriteLine($"Date: {appointment?.AppointmentDate.ToString("yyyy-MM-dd HH:mm")}, Doctor: Dr. {doctor?.Name} ({doctor?.Specialization})");
                    Console.WriteLine($"  Diagnosis: {record.Diagnosis}");
                    Console.WriteLine($"  Prescription: {record.Prescription}");
                }
                Console.WriteLine($"------------------------------------");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid ID format. Please enter a number.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        // --- Data Persistence and Export ---

        private static void SaveData()
        {
            try
            {
                var dataStore = new DataStore
                {
                    Patients = _patientRepo.GetAll(),
                    Doctors = _doctorRepo.GetAll(),
                    Appointments = _appointmentRepo.GetAll(),
                    MedicalRecords = _recordRepo.GetAll()
                };

                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(dataStore, options);
                File.WriteAllText(dataFilePath, jsonString);
                Console.WriteLine($"=> Data successfully saved to: {dataFilePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving data: {ex.Message}");
            }
        }

        private static void LoadData()
        {
            if (!File.Exists(dataFilePath))
            {
                Console.WriteLine("Data file not found. A new one will be created upon saving.");
                return;
            }

            try
            {
                string jsonString = File.ReadAllText(dataFilePath);
                var dataStore = JsonSerializer.Deserialize<DataStore>(jsonString);

                if (dataStore != null)
                {
                    _patientRepo.LoadData(dataStore.Patients);
                    _doctorRepo.LoadData(dataStore.Doctors);
                    _appointmentRepo.LoadData(dataStore.Appointments);
                    _recordRepo.LoadData(dataStore.MedicalRecords);
                    Console.WriteLine("=> Data loaded successfully.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data: {ex.Message}");
            }
        }

        private static void ExportPatientsToCsv()
        {
            string exportFilePath = "patients_report.csv";
            var patients = _patientRepo.GetAll();

            if (!patients.Any())
            {
                Console.WriteLine("There are no patients to export.");
                return;
            }

            try
            {
                var csvBuilder = new StringBuilder();
                csvBuilder.AppendLine("Id,Name,ContactNumber,DateOfBirth,BloodType");

                foreach (var p in patients)
                {
                    csvBuilder.AppendLine($"{p.Id},{p.Name},{p.ContactNumber},{p.DateOfBirth.ToShortDateString()},{p.BloodType}");
                }

                File.WriteAllText(exportFilePath, csvBuilder.ToString(), Encoding.UTF8);
                Console.WriteLine($"=> Patient data successfully exported to: {exportFilePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error exporting data: {ex.Message}");
            }
        }
    }
}