using System;
using System.Collections.Generic;
using System.Linq;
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
            else throw new ServiceException("Ya existe un campeonato de F1 para ese año.");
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
            else throw new ServiceException("Ya existe un circuito con el nombre " + circuit.Name + ".");
        }

        private void SaveRace(Race race)
        {
            // Restricción: No puede haber dos carrera en la misma fecha
            if (!dal.GetWhere<Race>(x => x.Date == race.Date).Any())
            {
                dal.Insert<Race>(race);
                dal.Commit();
            }
            else throw new ServiceException("Ya existe una carrera en la fecha " + race.Date.ToString("dd/MM/yyyy") + ".");
        }

        private void SaveTeam(Team team)
        {
            // Restricción: No puede haber dos equipos con el mismo nombre
            if (dal.GetById<Team>(team.Name) == null)
            {
                dal.Insert<Team>(team);
                dal.Commit();
            }
            else throw new ServiceException("Ya existe un equipo con el nombre " + team.Name + ".");
        }

        //
        // Resto de métodos necesarios para el servicio
        //

        // Consultas generales
        public IList<Race> GetAllRaces()
        {
            return new List<Race>(dal.GetAll<Race>());
        }

        //CU1
        public void AddDriver(Driver driver)
        {
            // Restricción: No puede haber dos conductores con el mismo codigo
            if (dal.GetById<Driver>(driver.Code) == null)
            {
                dal.Insert<Driver>(driver);
                dal.Commit();
            }
            else throw new ServiceException("Ya existe un piloto con el código " + driver.Code + ".");
        }

        //CU2
        public IList<Team> GetAllTeams()
        {
            return new List<Team>(dal.GetAll<Team>());
        }

        public IList<Driver> GetDriversWithoutTeamToday()
        {
            List<Driver> result = new List<Driver>();
            foreach (Driver d in new List<Driver>(dal.GetAll<Driver>()))
            {
                if (!d.HasActiveContract(DateTime.Today))
                    result.Add(d);
            }
            return result;
        }

        public void HireDriver(Driver driver, Team team, DateTime start, DateTime endContract, DriverRole role)
        {
            if (start.Date > DateTime.Today || endContract.Date < DateTime.Today)
                throw new ServiceException("Las fechas del contrato deben incluir el día de hoy.");

            if (driver.HasActiveContract(DateTime.Today))
                throw new ServiceException("El piloto ya tiene un equipo asignado hoy.");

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
                throw new ServiceException("La carrera ya se ha disputado.");

            Contract contract = driver.GetActiveContract(now);
            if (contract == null)
                throw new ServiceException("El piloto no tiene ningún contrato en vigor.");

            if (race.HasDriver(driver))
                throw new ServiceException("El piloto ya está inscrito en esta carrera.");

            if (!race.TeamHasRoom(contract.Team))
                throw new ServiceException("El equipo ya tiene dos pilotos inscritos en esta carrera.");

            dal.Insert<Participation>(new Participation(contract, race));
            dal.Commit();
        }

        public void UnregisterDriverFromRace(Race race, Driver driver)
        {
            if (!race.IsUpcoming(DateTime.Now))
                throw new ServiceException("La carrera ya se ha disputado.");

            Participation p = race.GetParticipationOf(driver);
            if (p == null)
                throw new ServiceException("El piloto no está inscrito en esta carrera.");

            dal.Delete<Participation>(p);
            dal.Commit();
        }

        //CU4
        public IList<Participation> GetParticipationsOfRace(Race race)
        {
            return race.Participations.ToList();
        }

        public void AddEvent(Race race, IList<Participation> participants, DateTime timeStamp,
                             string description, int lap, IncidentType type)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ServiceException("La descripción no puede estar vacía.");
            if (!race.IsValidLap(lap))
                throw new ServiceException("La vuelta no es válida para esta carrera.");
            if (participants == null || participants.Count == 0)
                throw new ServiceException("Debe haber al menos un piloto implicado.");

            Event ev;
            if (type == IncidentType.None)
                ev = new Event(description, lap, timeStamp, race);
            else
                ev = new Noted(description, lap, timeStamp, type, race);

            foreach (Participation p in participants)
            {
                if (!race.HasParticipation(p))
                    throw new ServiceException("El piloto seleccionado no participa en esta carrera.");
                ev.AddParticipant(p);
            }

            if (ev is Noted noted)
                dal.Insert<Noted>(noted);
            else
                dal.Insert<Event>(ev);

            dal.Commit();
        }

        //CU5
        public IList<Noted> GetNotedPendingReview(Race race)
        {
            return race.GetNotedEventsPendingReview();
        }

        public void ReviewNoted(Noted noted, bool mustInvestigate)
        {
            if (!noted.IsPendingReview())
                throw new ServiceException("Este evento ya ha sido revisado.");

            noted.Review(mustInvestigate);
            dal.Commit();
        }

        //CU6
        public IList<Noted> GetInvestigatedEventsPendingPenalty(Race race)
        {
            if (race == null)
                throw new ServiceException("La carrera no puede ser nula.");

            Race dbRace = dal.GetById<Race>(race.Id);
            if (dbRace == null)
                throw new ServiceException("La carrera seleccionada no existe.");

            return dbRace.GetInvestigatedEventsPendingPenalty();
        }

        public void CloseInvestigationWithoutPenalty(Noted noted)
        {
            Noted dbNoted = GetAndValidateInvestigatedNoted(noted);

            Participation targetParticipation = dbNoted.InvolvedParticipants?.FirstOrDefault();
            if (targetParticipation == null)
                throw new ServiceException("El evento investigado no tiene pilotos implicados.");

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
                throw new ServiceException("El evento seleccionado no puede ser nulo.");

            Noted dbNoted = dal.GetById<Noted>(noted.Id);
            if (dbNoted == null)
                throw new ServiceException("El evento seleccionado no existe.");

            if (dbNoted.Investigated != UnderInvestigation.Yes)
                throw new ServiceException("El evento debe estar bajo investigación.");

            if (dbNoted.Penalty != null)
                throw new ServiceException("El evento ya tiene una sanción asignada.");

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
                throw new ServiceException("La participación no puede ser nula.");

            Participation dbParticipation = dal.GetById<Participation>(participation.Id);
            if (dbParticipation == null)
                throw new ServiceException("La participación seleccionada no existe.");

            if (!dbNoted.IsParticipantInvolved(dbParticipation))
                throw new ServiceException("El piloto seleccionado no está implicado en este evento.");

            if (type == PenaltyType.NoFurtherAction)
                throw new ServiceException("Una sanción no puede ser de tipo NoFurtherAction.");

            if (application == PenaltyApplication.None)
                throw new ServiceException("La aplicación de la sanción debe ser Driver o Team.");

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
