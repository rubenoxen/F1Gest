using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using F1Gest.Entities;


namespace F1Gest.Services
{
    public interface IF1GestService
    {
        // Borrar todos los datos de la BD
        void RemoveAllData();

        // Salvar todos los cambios que haya habido en el contexto de la aplicación desde la última vez que se hizo Commit
        void Commit();

        // Necesario para la inicialización de la BD
        void DBInitialization();

        // A partir de aquí los necesarios para los CU solicitados
        
        // Consultas generales
        IList<Race> GetAllRaces();

        //CU1
        void AddDriver(Driver driver);

        //CU2
        IList<Team> GetAllTeams();
        IList<Driver> GetDriversWithoutTeamToday();
        void HireDriver(Driver driver, Team team, DateTime start, DateTime endContract, DriverRole role);

        // CU 3
        IList<Race> GetUpcomingRaces();
        IList<Driver> GetRegisteredDrivers(Race race);
        IList<Driver> GetDriversAvailableForRace(Race race);
        void RegisterDriverInRace(Race race, Driver driver);
        void UnregisterDriverFromRace(Race race, Driver driver);

        //CU4
        IList<Participation> GetParticipationsOfRace(Race race);
        void AddEvent(Race race, IList<Participation> participants, DateTime timeStamp,
                      string description, int lap, IncidentType type);

        //CU5
        IList<Noted> GetNotedPendingReview(Race race);
        void ReviewNoted(Noted noted, bool mustInvestigate);

        //CU6
        IList<Noted> GetInvestigatedEventsPendingPenalty(Race race);
        void CloseInvestigationWithoutPenalty(Noted noted);

        //CU7
        Noted GetInvestigatedEventDetails(Noted noted);
        void PenalizeEvent(Noted noted, Participation participation, PenaltyType type, PenaltyApplication application, bool servedDuringRace);

        // CU 8
        IList<Penalty> GetPenalizedEvents(Race race);
    }
}
