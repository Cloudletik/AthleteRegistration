using System.Collections.Generic;

namespace AthleteRegistration.Model
{
    public interface IAthleteRepository
    {
        void CreateAthlete(string fullName, string gender, double weight, string sportType);
        bool DeleteAthlete(int id);
        Athlete ReadAthlete(int id);
        bool UpdateAthlete(int id, string fullName = null, string gender = null, double? weight = null, string sportType = null);
        List<Athlete> GetAllAthletes();
        Dictionary<string, List<Athlete>> GroupAthletesBySportType();
        Dictionary<string, int> CountAthletesByCategory();
        void LoadAllData();
    }
}