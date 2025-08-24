using HospitalSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace HospitalSystem.Repositories
{
    public class AppointmentRepository
    {
        private List<Appointment> _appointments = new List<Appointment>();
        private int _nextId = 1;

        public void Add(Appointment appointment)
        {
            appointment.Id = _nextId++;
            _appointments.Add(appointment);
        }

        public Appointment? GetById(int id) => _appointments.FirstOrDefault(a => a.Id == id);
        public List<Appointment> GetAll() => _appointments;

        public void LoadData(List<Appointment> appointments)
        {
            _appointments = appointments;
            _nextId = appointments.Any() ? appointments.Max(a => a.Id) + 1 : 1;
        }
    }
}