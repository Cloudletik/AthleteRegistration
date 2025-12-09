using System;
using System.Collections.Generic;
using System.Linq;

namespace AthleteRegistration.Model
{
    public class Athlete : IDomainObject
    {
        public int Id { get; set; }
        public string FullName { get; set; } // фулл нейм
        public string Gender { get; set; } // пол
        public double Weight { get; set; } // в кг
        public string SportType { get; set; } // вид спорта
        public string Category
        {
            get
            {
                if (Weight < 60) return "Легкая";
                if (Weight <= 80) return "Средняя";
                return "Тяжелая";
            }
        } // Автоматически по весу

        public Athlete(int id, string fullName, string gender, double weight, string sportType)
        {
            Id = id;
            FullName = fullName;
            Gender = gender;
            Weight = weight;
            SportType = sportType;
        }

        public override string ToString()
        {
            return $"ID: {Id}, ФИО: {FullName}, Пол: {Gender}, Вес: {Weight:F1} кг, Вид спорта: {SportType}, Категория: {Category}";
        }
    }
}