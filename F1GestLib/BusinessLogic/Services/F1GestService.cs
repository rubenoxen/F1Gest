using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

using F1Gest.Entities;
using F1Gest.Persistence;


namespace F1Gest.Services
{
    public class F1GestService: IF1GestService
    {
        private readonly IDAL dal;

        public F1GestService(IDAL dal)
        {
            this.dal = dal;
        }

        /// <summary>
        /// Borra todos los datos de la BD
        /// </summary>
        public void RemoveAllData()
        {
            dal.RemoveAllData();
        }

        /// <summary>
        /// Salva todos los cambios que haya habido en el contexto de la aplicación desde la última vez que se hizo Commit
        /// </summary>
        public void Commit()
        {
            dal.Commit();
        }

        /// <summary>
        /// Inicializa los datos para que haya ciertos datos para poder usarlos luego
        /// </summary>
        public void DBInitialization()
        {
            RemoveAllData();

            // Dar de alta ciertos datos relevantes para el sistema

            F1Championship f12026 = new F1Championship("https://www.fia.com/regulation/category/110", 2026);
            SaveF1Championship(f12026);

            Circuit cAlbert = new Circuit("Australia", 5.303, "Albert Park");
            SaveCircuit(cAlbert);
            Circuit cShanghai = new Circuit("China", 5.451, "Shanghai");
            SaveCircuit(cShanghai);
            Circuit cCatalunya = new Circuit("España", 4.627, "Catalunya");
            SaveCircuit(cCatalunya);
            Circuit cLasVegas = new Circuit("EE.UU.", 3.650, "Las Vegas");
            SaveCircuit(cLasVegas);
            Circuit cLosail = new Circuit("Catar", 5.380, "Losail");
            SaveCircuit(cLosail);
            Circuit cYas = new Circuit("Abu Dabi", 5.554, "Yas Marina");
            SaveCircuit(cYas);

            Race rAlbert = new Race(new DateTime(2026, 3, 8), 58, f12026, cAlbert); //2601
            SaveRace(rAlbert);
            Race rShanghai = new Race(new DateTime(2026, 3, 15), 56, f12026, cShanghai); //2602
            SaveRace(rShanghai);
			//
			// PARA LAS PRUEBAS CON LOS ALUMNOS HABRÁ QUE DEFINIR UNA CARRERA POSTERIOR A LA FECHA DE ENTREGA
			// SI QUIERO QUE SEA ESTA TOCARÁ PONER LA FECHA DE 23/12/26 PAR ALA ENTREGA FINAL
			// Y 31/01/27 PERO HABRÁ QUE PROBAR LOS CONTRATOS DE LOS PILOTOS
			//
            Race rLasVegas = new Race(new DateTime(2026, 11, 22), 50, f12026, cLasVegas); // 2622, 
            SaveRace(rLasVegas);
            Race rLosail = new Race(new DateTime(2026, 11, 29), 57, f12026, cLosail); // 2623, 
            SaveRace(rLosail);
            Race rYas = new Race(new DateTime(2026, 12, 6), 58, f12026, cYas); // 2624, 
            SaveRace(rYas);
            // Dos carrera posteriores para las pruebas tanto en la entrega final como en la recuperación
            Race rTest1 = new Race(new DateTime(2027, 2, 21), 66, f12026, cCatalunya); // 2629, 
            SaveRace(rTest1);
            Race rTest2 = new Race(new DateTime(2027, 2, 28), 66, f12026, cCatalunya); // 2630, 
            SaveRace(rTest2);

            Team redBull = new Team("Milton Key, Reino Unido", "Oracle Red Bull Racing", "Laurent Mekies");
            SaveTeam(redBull);
            Team aston = new Team("Silverstone, Reino Unido", "Aston Martin Aramco Formula One", "Adrian Newey");
            SaveTeam(aston);
            Team ferrari = new Team("Maranello, Italia", "Scuderia Ferrari HP", "Fred Vasseur");
            SaveTeam(ferrari);
            Team mercedes = new Team("Brakley, Reino Unido", "Mercedes-AMG Petronas Formula One", "Toto Wolf");
            SaveTeam(mercedes);

        }

        private void SaveF1Championship(F1Championship championship)
        {
            // Restricción: No pueden haber dos campeonatos en el mismo año
            if (dal.GetById<F1Championship>(championship.Year) == null)
            {
                dal.Insert<F1Championship>(championship);
                dal.Commit();
            }
            else throw new ServiceException("F1Championship already exists");
        }

        private void SaveCircuit(Circuit circuit)
        {
            // Restricción: No puede haber dos circuitos con el mismo nombre
            //if (!dal.GetWhere<Circuit>(x => x.Name == circuit.Name).Any())
            if (dal.GetById<Circuit>(circuit.Name) == null)
            {
                dal.Insert<Circuit>(circuit);
                dal.Commit();
            }
            else throw new ServiceException("Circuit with Name " + circuit.Name + " already exists");
        }

        private void SaveRace(Race race)
        {
            // Restricción: No puede haber dos carrera en la misma fecha
            if (!dal.GetWhere<Race>(x => x.Date == race.Date).Any())
            {
                dal.Insert<Race>(race);
                dal.Commit();
            }
            else throw new ServiceException("There is already a race on date " + race.Date);
        }

        private void SaveTeam(Team team)
        {
            // Restricción: No puede haber dos equipos con el mismo nombre
            if (dal.GetById<Team>(team.Name) == null)
            {
                dal.Insert<Team>(team);
                dal.Commit();
            }
            else throw new ServiceException("Team with Name " + team.Name + " already exists");
        }

        //
        // Resto de métodos necesarios para el servicio
        //

        //CU1
        public void AddDriver(Driver driver)
        {
            // Restricción: No puede haber dos conductores con el mismo codigo
            if (dal.GetById<Driver>(driver.Code) == null)
            {
                dal.Insert<Driver>(driver);
                dal.Commit();
            }
            else throw new ServiceException("Driver with Code " + driver.Code + " already exists");
        }

        //CU2
        private bool HasActiveContractToday(Driver driver)
        {
            return driver.Contracts.Any(c => c.Start.Date <= DateTime.Today && DateTime.Today <= c.EndContract.Date);
        }

        public IList<Team> GetAllTeams()
        {
            return new List<Team>(dal.GetAll<Team>());
        }

        public IList<Driver> GetDriversWithoutTeamToday()
        {
            List<Driver> result = new List<Driver>();
            foreach (Driver d in new List<Driver>(dal.GetAll<Driver>()))
            {
                if (!HasActiveContractToday(d))
                    result.Add(d);
            }
            return result;
        }

        public void HireDriver(Driver driver, Team team, DateTime start, DateTime endContract, DriverRole role)
        {
            if (start.Date > DateTime.Today || endContract.Date < DateTime.Today)
                throw new ServiceException("Contract dates must include today");

            if (HasActiveContractToday(driver))
                throw new ServiceException("Driver already has a team today");

            Contract contract = new Contract(endContract, role, start, driver, team);
            dal.Insert<Contract>(contract);
            dal.Commit();
        }

        //CU3
        public IList<Race> GetUpcomingRaces()
        {
            DateTime now = DateTime.Now;
            return dal.GetWhere<Race>(r => r.Date > now)
                      .OrderBy(r => r.Date)
                      .ToList();
        }

        public IList<Driver> GetRegisteredDrivers(Race race) =>
             race.GetRegisteredDrivers()
                 .OrderBy(d => d.Code)
                 .ToList();

        public IList<Driver> GetDriversAvailableForRace(Race race) =>
            race.GetAvailableDrivers(new List<Driver>(dal.GetAll<Driver>()), DateTime.Now)
                .OrderBy(d => d.Code)
                .ToList();

        public void RegisterDriverInRace(Race race, Driver driver)
        {
            DateTime now = DateTime.Now;

            if (!race.IsUpcoming(now))
                throw new ServiceException("The race has already taken place.");

            Contract contract = driver.GetActiveContract(now);
            if (contract == null)
                throw new ServiceException("The driver has no active contract.");

            if (race.HasDriver(driver))
                throw new ServiceException("The driver is already registered in this race.");

            if (!race.TeamHasRoom(contract.Team))
                throw new ServiceException("The team already has two drivers in this race.");

            dal.Insert<Participation>(new Participation(contract, race));
            dal.Commit();
        }

        public void UnregisterDriverFromRace(Race race, Driver driver)
        {
            if (!race.IsUpcoming(DateTime.Now))
                throw new ServiceException("The race has already taken place.");

            Participation p = race.GetParticipationOf(driver);
            if (p == null)
                throw new ServiceException("The driver is not registered in this race.");

            dal.Delete<Participation>(p);
            dal.Commit();
        }

        //CU4
        public List<Participation> GetParticipationsOfRace(Race race)
        {
            return race.Participations.ToList();
        }

        public void AddEvent(Race race, List<Participation> participants, DateTime timeStamp,
                             string description, int lap, IncidentType type)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ServiceException("The description cannot be empty.");
            if (!race.IsValidLap(lap))
                throw new ServiceException("The lap is not valid for this race.");
            if (participants.Count == 0)
                throw new ServiceException("At least one driver must be involved.");

            Event ev;
            if (type == IncidentType.None)
                ev = new Event(description, lap, timeStamp, race);
            else
                ev = new Noted(description, lap, timeStamp, type, race);

            foreach (Participation p in participants)
            {
                if (!race.HasParticipation(p))
                    throw new ServiceException("The driver does not participate in this race.");
                ev.AddParticipant(p);
            }

            dal.Insert<Event>(ev);
            dal.Commit();
        }

        //CU5
        public List<Noted> GetNotedPendingReview(Race race)
        {
            return dal.GetAll<Noted>()
                      .Where(n => n.Race == race && n.IsPendingReview())
                      .OrderBy(n => n.TimeStamp)
                      .ToList();
        }

        public void ReviewNoted(Noted noted, bool mustInvestigate)
        {
            if (!noted.IsPendingReview())
                throw new ServiceException("This event has already been reviewed.");

            noted.Review(mustInvestigate);
            dal.Commit();
        }

        //CU6
        public IEnumerable<Race> GetAllRaces()
        {
            return new List<Race>(dal.GetAll<Race>());
        }

        public IEnumerable<Noted> GetInvestigatedEventsPendingPenalty(Race race)
        {
            if (race == null)
                throw new ServiceException("Race cannot be null.");

            Race dbRace = dal.GetById<Race>(race.Id);
            if (dbRace == null)
                throw new ServiceException("Race does not exist.");

            return dbRace.GetInvestigatedEventsPendingPenalty();
        }

        public void CloseInvestigationWithoutPenalty(Noted noted)
        {
            Noted dbNoted = GetAndValidateInvestigatedNoted(noted);

            Participation targetParticipation = dbNoted.InvolvedParticipants?.FirstOrDefault();
            if (targetParticipation == null)
                throw new ServiceException("The investigated event has no involved participants.");

            Penalty noActionPenalty = new Penalty(
                PenaltyApplication.None,
                PenaltyType.NoFurtherAction,
                dbNoted,
                targetParticipation
            );

            dbNoted.AssignPenalty(noActionPenalty);
            dal.Insert<Penalty>(noActionPenalty);
            dal.Commit();
        }

        //CU7
        private Noted GetAndValidateInvestigatedNoted(Noted noted)
        {
            if (noted == null)
                throw new ServiceException("Noted event cannot be null.");

            Noted dbNoted = dal.GetById<Noted>(noted.Id);
            if (dbNoted == null)
                throw new ServiceException("Noted event does not exist.");

            if (dbNoted.Investigated != UnderInvestigation.Yes)
                throw new ServiceException("The event must be under investigation.");

            if (dbNoted.Penalty != null)
                throw new ServiceException("The event already has a penalty assigned.");

            return dbNoted;
        }

        public Noted GetInvestigatedEventDetails(Noted noted)
        {
            return GetAndValidateInvestigatedNoted(noted);
        }

        public void PenalizeEvent(Noted noted, Participation participation, PenaltyType type, PenaltyApplication application, bool servedDuringRace)
        {
            Noted dbNoted = GetAndValidateInvestigatedNoted(noted);

            if (participation == null)
                throw new ServiceException("Participation cannot be null.");

            Participation dbParticipation = dal.GetById<Participation>(participation.Id);
            if (dbParticipation == null)
                throw new ServiceException("Participation does not exist.");

            if (!dbNoted.IsParticipantInvolved(dbParticipation))
                throw new ServiceException("The selected driver is not involved in this event.");

            if (type == PenaltyType.NoFurtherAction)
                throw new ServiceException("A penalty cannot have type NoFurtherAction.");

            if (application == PenaltyApplication.None)
                throw new ServiceException("Penalty application must be Driver or Team.");

            Penalty penalty = new Penalty(application, type, dbNoted, dbParticipation);
            penalty.ServedDuringRace = servedDuringRace;

            dbNoted.AssignPenalty(penalty);
            dal.Insert<Penalty>(penalty);
            dal.Commit();
        }

        //CU8
        public IList<Penalty> GetPenalizedEvents(Race race)
        {
            return dal.GetWhere<Penalty>(p => p.NotedEvent.Race.Id == race.Id
                                           && p.Type != PenaltyType.NoFurtherAction
                                           && p.Application != PenaltyApplication.None)
                      .OrderBy(p => p.NotedEvent.TimeStamp)
                      .ToList();
        }
    }
}
