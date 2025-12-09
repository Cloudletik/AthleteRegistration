using System.Collections.Generic;
using AthleteRegistration.Model;

namespace AthleteRegistration.DataAccessLayer
{
    public interface IAthleteRepository
    {
        void LoadAllData();
        void CreateAthlete(string fullName, string gender, double weight, string sportType);
        bool DeleteAthlete(int id);
        Athlete ReadAthlete(int id);
        bool UpdateAthlete(int id, string fullName = null, string gender = null, double? weight = null, string sportType = null);
        List<Athlete> GetAllAthletes();
        // Б-Ф 1 группировка по виду спорта
        Dictionary<string, List<Athlete>> GroupAthletesBySportType();
        // Б-Ф 2 подсчет по категориям
        Dictionary<string, int> CountAthletesByCategory();
    }
}