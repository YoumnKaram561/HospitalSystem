using HospitalSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace HospitalSystem.Repositories
{
    public class MedicalRecordRepository
    {
        private List<MedicalRecord> _records = new List<MedicalRecord>();
        private int _nextId = 1;

        public void Add(MedicalRecord record)
        {
            record.Id = _nextId++;
            _records.Add(record);
        }

        public List<MedicalRecord> GetAll() => _records;

        public void LoadData(List<MedicalRecord> records)
        {
            _records = records;
            _nextId = records.Any() ? records.Max(r => r.Id) + 1 : 1;
        }
    }
}