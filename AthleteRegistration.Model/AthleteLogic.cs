using System;
using System.Collections.Generic;
using System.Linq;
using AthleteRegistration.Model;

namespace AthleteRegistration.Model
{
    public class AthleteLogic
    {
        private List<Athlete> athletes = new List<Athlete>();
        private int nextId = 1;

        /// <summary>
        /// загрузка всех данных 
        /// </summary>
        public void LoadAllData()
        {
            athletes.Clear();
            nextId = 1;

            /// <summary>
            /// для демонстрации
            /// </summary>
            AddAthlete("Иванов Иван Иванович", "М", 55.5, "Плавание");
            AddAthlete("Петрова Анна Сергеевна", "Ж", 65.0, "Бег");
            AddAthlete("Сидоров Петр Петрович", "М", 85.0, "Борьба");
            nextId = 4;
        }

        /// <summary>
        /// создание
        /// </summary>

        public void AddAthlete(string fullName, string gender, double weight, string sportType)
        {
            var athlete = new Athlete(nextId++, fullName, gender, weight, sportType);
            athletes.Add(athlete);
        }
        /// <summary>
        /// удаление
        /// </summary>
        public bool DeleteAthlete(int id)
        {
            var athlete = athletes.FirstOrDefault(a => a.Id == id);
            if (athlete != null)
            {
                athletes.Remove(athlete);
                return true;
            }
            return false;
        }
        /// <summary>
        /// чтени / поиск
        /// </summary>
        public Athlete ReadAthlete(int id)
        {
            return athletes.FirstOrDefault(a => a.Id == id);
        }
        /// <summary>
        /// поиск ID ф
        /// </summary>
        public List<Athlete> FindBySurname(string surname)
        {
            return athletes.Where(a => !string.IsNullOrEmpty(a.FullName) &&
                                       a.FullName.Split(' ')[0].ToLower() == surname.ToLower()).ToList();
        }
        /// <summary>
        /// изм
        /// </summary>
        public bool UpdateAthlete(int id, string fullName = null, string gender = null, double? weight = null, string sportType = null)
        {
            var athlete = athletes.FirstOrDefault(a => a.Id == id);
            if (athlete != null)
            {
                if (!string.IsNullOrEmpty(fullName)) athlete.FullName = fullName;
                if (!string.IsNullOrEmpty(gender)) athlete.Gender = gender;
                if (weight.HasValue) athlete.Weight = weight.Value;
                if (!string.IsNullOrEmpty(sportType)) athlete.SportType = sportType;
                return true;
            }
            return false;
        }
        /// <summary>
        /// б/ф группировки по виду спорта
        /// </summary>
        public Dictionary<string, List<Athlete>> GroupAthletesBySportType()
        {
            return athletes.GroupBy(a => a.SportType).ToDictionary(g => g.Key, g => g.ToList());
        }
        /// <summary>
        /// б/ф группировки по весовым
        /// </summary>
        public Dictionary<string, int> CountAthletesByCategory()
        {
            return athletes.GroupBy(a => a.Category).ToDictionary(g => g.Key, g => g.Count());
        }
        /// <summary>
        /// весь список
        /// <summary>
        public List<Athlete> GetAllAthletes()
        {
            return athletes;
        }
    }

}