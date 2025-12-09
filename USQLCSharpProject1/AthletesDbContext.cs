using System.Data.Entity;
using AthleteRegistration.Model;

namespace AthleteRegistration.DataAccessLayer
{
    public class AthletesDbContext : DbContext
    {
        static AthletesDbContext()
        {
            Database.SetInitializer(new CreateDatabaseIfNotExists<AthletesDbContext>());
        }

        /// <summary>
        /// Конструктор: использует connection string из app.config по имени "AthletesConnectionString".
        /// </summary>
        public AthletesDbContext() : base("name=AthletesConnectionString")
        {
        }

        public DbSet<Athlete> Athletes { get; set; }
    }
}