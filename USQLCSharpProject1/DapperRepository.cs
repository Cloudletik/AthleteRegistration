using System;
using System.Collections.Generic;
using System.Linq;
using AthleteRegistration.Model;

namespace AthleteRegistration.DataAccessLayer
{
    /// <summary>
    /// класс для доступа к данным с использованием Dapper
    /// реализует интерфейс IAthleteRepository для CRUD и Б-Ф
    /// </summary>
    public class DapperRepository : IAthleteRepository
    {
        private List<Athlete> athletes = new List<Athlete>();
        private int nextId = 1;

        /// <summary>
        /// загружает тестовые данные в репозиторий
        /// </summary>
        public void LoadAllData()
        {
            athletes.Clear();
            nextId = 1;
            CreateAthlete("Иванов Иван Иванович", "М", 55.5, "Плавание");
            CreateAthlete("Петрова Анна Сергеевна", "Ж", 65.0, "Бег");
            CreateAthlete("Сидоров Петр Петрович", "М", 85.0, "Борьба");
            nextId = 4;
        }

        /// <summary>
        /// создаёт нового спортсмена и добавляет в список
        /// </summary>
        public void CreateAthlete(string fullName, string gender, double weight, string sportType)
        {
            var athlete = new Athlete(nextId++, fullName, gender, weight, sportType);
            athletes.Add(athlete);
        }

        /// <summary>
        /// удаляет спортсмена по ID, если он существует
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
        /// читает спортсмена по ID
        /// </summary>
        public Athlete ReadAthlete(int id)
        {
            return athletes.FirstOrDefault(a => a.Id == id);
        }

        /// <summary>
        /// обновляет данные спортсмена по ID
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
        /// возвращает список всех спортсменов
        /// </summary>
        public List<Athlete> GetAllAthletes()
        {
            return athletes;
        }

        /// <summary>
        /// группирует спортсменов по виду спорта Б-Ф 1
        /// </summary>
        public Dictionary<string, List<Athlete>> GroupAthletesBySportType()
        {
            return athletes.GroupBy(a => a.SportType).ToDictionary(g => g.Key, g => g.ToList());
        }

        /// <summary>
        /// подсчитывает количество спортсменов по категориям веса Б-Ф 2
        /// </summary>
        public Dictionary<string, int> CountAthletesByCategory()
        {
            return athletes.GroupBy(a => a.Category).ToDictionary(g => g.Key, g => g.Count());
        }
    }
}