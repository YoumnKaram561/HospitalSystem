using HospitalSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace HospitalSystem.Repositories
{
    public class PatientRepository
    {
        private List<Patient> _patients = new List<Patient>();
        private Dictionary<int, Patient> _patientIndex = new Dictionary<int, Patient>();
        private int _nextId = 1;

        public void Add(Patient patient)
        {
            patient.Id = _nextId++;
            _patients.Add(patient);
            _patientIndex[patient.Id] = patient;
        }

        public Patient? GetById(int id) => _patientIndex.GetValueOrDefault(id);
        public List<Patient> GetAll() => _patients;

        public void LoadData(List<Patient> patients)
        {
            _patients = patients;
            _patientIndex = patients.ToDictionary(p => p.Id);
            _nextId = patients.Any() ? patients.Max(p => p.Id) + 1 : 1;
        }
    }
}