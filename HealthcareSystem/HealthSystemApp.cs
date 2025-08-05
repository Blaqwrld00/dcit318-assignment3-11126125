using HealthcareSystem.Models;
using HealthcareSystem.Repositories;

namespace HealthcareSystem;

public class HealthSystemApp
{
    private Repository<Patient> _patientRepo;
    private Repository<Prescription> _prescriptionRepo;
    private Dictionary<int, List<Prescription>> _prescriptionMap;

    public HealthSystemApp()
    {
        _patientRepo = new Repository<Patient>();
        _prescriptionRepo = new Repository<Prescription>();
        _prescriptionMap = new Dictionary<int, List<Prescription>>();
    }

    public void SeedData()
    {
        // Add 2-3 Patient objects to the patient repository
        _patientRepo.Add(new Patient(1, "John Doe", 35, "Male"));
        _patientRepo.Add(new Patient(2, "Jane Smith", 28, "Female"));
        _patientRepo.Add(new Patient(3, "Mike Johnson", 45, "Male"));

        // Add 4-5 Prescription objects to the prescription repository (with valid PatientIds)
        _prescriptionRepo.Add(new Prescription(1, 1, "Aspirin", DateTime.Now.AddDays(-10)));
        _prescriptionRepo.Add(new Prescription(2, 1, "Ibuprofen", DateTime.Now.AddDays(-5)));
        _prescriptionRepo.Add(new Prescription(3, 2, "Amoxicillin", DateTime.Now.AddDays(-7)));
        _prescriptionRepo.Add(new Prescription(4, 2, "Vitamin D", DateTime.Now.AddDays(-3)));
        _prescriptionRepo.Add(new Prescription(5, 3, "Lisinopril", DateTime.Now.AddDays(-1)));
    }

    public void BuildPrescriptionMap()
    {
        // Loop through all prescriptions, group them by PatientId, and populate _prescriptionMap
        var allPrescriptions = _prescriptionRepo.GetAll();

        foreach (var prescription in allPrescriptions)
        {
            if (!_prescriptionMap.ContainsKey(prescription.PatientId))
            {
                _prescriptionMap[prescription.PatientId] = new List<Prescription>();
            }
            _prescriptionMap[prescription.PatientId].Add(prescription);
        }
    }

    public void PrintAllPatients()
    {
        Console.WriteLine("=== All Patients ===");
        var patients = _patientRepo.GetAll();
        foreach (var patient in patients)
        {
            Console.WriteLine($"ID: {patient.Id}, Name: {patient.Name}, Age: {patient.Age}, Gender: {patient.Gender}");
        }
        Console.WriteLine();
    }

    public void PrintPrescriptionsForPatient(int patientId)
    {
        var prescriptions = GetPrescriptionsByPatientId(patientId);
        var patient = _patientRepo.GetById(p => p.Id == patientId);

        if (patient == null)
        {
            Console.WriteLine($"Patient with ID {patientId} not found.");
            return;
        }

        Console.WriteLine($"=== Prescriptions for {patient.Name} (ID: {patientId}) ===");
        if (prescriptions.Count == 0)
        {
            Console.WriteLine("No prescriptions found for this patient.");
        }
        else
        {
            foreach (var prescription in prescriptions)
            {
                Console.WriteLine($"ID: {prescription.Id}, Medication: {prescription.MedicationName}, Date Issued: {prescription.DateIssued:yyyy-MM-dd}");
            }
        }
        Console.WriteLine();
    }

    public List<Prescription> GetPrescriptionsByPatientId(int patientId)
    {
        if (_prescriptionMap.ContainsKey(patientId))
        {
            return _prescriptionMap[patientId];
        }
        return new List<Prescription>();
    }
}