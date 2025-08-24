using System;

namespace HospitalSystem.Models
{
    public class Patient : Person
    {
        public DateTime DateOfBirth { get; set; }
        public string? BloodType { get; set; }
    }
}