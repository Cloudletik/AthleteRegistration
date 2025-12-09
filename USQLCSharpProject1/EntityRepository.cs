using System.Collections.Generic;
using System.Linq;
using AthleteRegistration.Model;
using System.Data.Entity;

namespace AthleteRegistration.DataAccessLayer
{
    /// <summary>
    /// класс для доступа к данным с использованием фреймворк
    /// реализует интерфейс IAthleteRepository CRUD, Б-Ф
    /// </summary>
    public class EntityRepository : IAthleteRepository
    {
        private readonly AthletesDbContext _context;

        /// <summary>
        /// конструктор инициализирует контекст БД
        /// </summary>
        public EntityRepository()
        {
            _context = new AthletesDbContext();
        }

        /// <summary>
        /// загружает тестовые данные в БД 
        /// </summary>
        public void LoadAllData()
        {
            // Очистка и добавление тестовых данных
            _context.Athletes.RemoveRange(_context.Athletes);
            _context.SaveChanges();

            CreateAthlete("Иванов Иван Иванович", "М", 55.5, "Плавание");
            CreateAthlete("Петрова Анна Сергеевна", "Ж", 65.0, "Бег");
            CreateAthlete("Сидоров Петр Петрович", "М", 85.0, "Борьба");
        }

        /// <summary>
        /// создаёт нового спортсмена и сохраняет в БД
        /// </summary>
        public void CreateAthlete(string fullName, string gender, double weight, string sportType)
        {
            var athlete = new Athlete(0, fullName, gender, weight, sportType); // ID генерируется БД
            _context.Athletes.Add(athlete);
            _context.SaveChanges();
        }

        /// <summary>
        /// удаляет спортсмена по ID, если он есть
        /// </summary>
        public bool DeleteAthlete(int id)
        {
            var athlete = _context.Athletes.Find(id);
            if (athlete == null) return false;
            _context.Athletes.Remove(athlete);
            _context.SaveChanges();
            return true;
        }

        /// <summary>
        /// читает спортсмена по ID
        /// </summary>
        public Athlete ReadAthlete(int id)
        {
            return _context.Athletes.Find(id);
        }

        /// <summary>
        /// обновляет данные спортсмена по ID 
        /// </summary>
        public bool UpdateAthlete(int id, string fullName = null, string gender = null, double? weight = null, string sportType = null)
        {
            var athlete = _context.Athletes.Find(id);
            if (athlete == null) return false;

            if (!string.IsNullOrEmpty(fullName)) athlete.FullName = fullName;
            if (!string.IsNullOrEmpty(gender)) athlete.Gender = gender;
            if (weight.HasValue) athlete.Weight = weight.Value;
            if (!string.IsNullOrEmpty(sportType)) athlete.SportType = sportType;

            _context.SaveChanges();
            return true;
        }

        /// <summary>
        /// возвращает список всех спортсменов
        /// </summary>
        public List<Athlete> GetAllAthletes()
        {
            return _context.Athletes.ToList();
        }

        /// <summary>
        /// группирует спортсменов по виду спорта Б-Ф 1
        /// </summary>
        public Dictionary<string, List<Athlete>> GroupAthletesBySportType()
        {
            return _context.Athletes.GroupBy(a => a.SportType).ToDictionary(g => g.Key, g => g.ToList());
        }

        /// <summary>
        /// подсчитывает количество спортсменов по категориям веса Б-Ф 1
        /// </summary>
        public Dictionary<string, int> CountAthletesByCategory()
        {
            return _context.Athletes.GroupBy(a => a.Category).ToDictionary(g => g.Key, g => g.Count());
        }
    }
}