using HospitalSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace HospitalSystem.Repositories
{
    public class DoctorRepository
    {
        private List<Doctor> _doctors = new List<Doctor>();
        private Dictionary<int, Doctor> _doctorIndex = new Dictionary<int, Doctor>();
        private int _nextId = 1;

        public void Add(Doctor doctor)
        {
            doctor.Id = _nextId++;
            _doctors.Add(doctor);
            _doctorIndex[doctor.Id] = doctor;
        }

        public Doctor? GetById(int id) => _doctorIndex.GetValueOrDefault(id);
        public List<Doctor> GetAll() => _doctors;

        public void LoadData(List<Doctor> doctors)
        {
            _doctors = doctors;
            _doctorIndex = doctors.ToDictionary(d => d.Id);
            _nextId = doctors.Any() ? doctors.Max(d => d.Id) + 1 : 1;
        }
    }
}