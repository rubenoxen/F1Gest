using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Race
    {
        public Race()
        {
            Events = new List<Event>();
            Participations = new List<Participation>();
        }

        public Race(DateTime date, int laps, F1Championship championship, Circuit circuit) : this()
        {
            this.Date = date;
            this.Laps = laps;
            this.Championship = championship;
            this.Circuit = circuit;
        }

        //CU3

        
        // Indica si la carrera aún no se ha disputado
        public bool IsUpcoming(DateTime now) => Date > now;

        
        // Indica si el piloto ya está inscrito en la carrera
        public bool HasDriver(Driver d) =>
            Participations.Any(p => p.Contract.Driver.Code == d.Code);

        // Indica si el equipo aún puede inscribir pilotos (máximo 2 por carrera)
        public bool TeamHasRoom(Team t) =>
            Participations.Count(p => p.Contract.Team.Name == t.Name) < 2;

       
        // Pilotos inscritos en la carrera
        public IList<Driver> GetRegisteredDrivers() =>
            Participations.Select(p => p.Contract.Driver).ToList();

        
        // Participación del piloto en la carrera, o null si no está inscrito
        public Participation GetParticipationOf(Driver d) =>
            Participations.FirstOrDefault(p => p.Contract.Driver.Code == d.Code);


        // Pilotos no inscritos, con contrato en vigor y cuyo equipo tiene hueco
        public IList<Driver> GetAvailableDrivers(IEnumerable<Driver> allDrivers, DateTime now) =>
            allDrivers.Where(d =>
            {
                if (HasDriver(d)) return false;
                Contract c = d.GetActiveContract(now);
                return c != null && TeamHasRoom(c.Team);
            }).ToList();

        //CU4
        public bool IsValidLap(int lap) => lap >= 0 && lap <= Laps;

        public bool HasParticipation(Participation participation) =>
            Participations.Any(p => p.Id == participation.Id);

        //CU5
        public IList<Noted> GetNotedEventsPendingReview() =>
            Events.OfType<Noted>()
                  .Where(n => n.IsPendingReview())
                  .OrderBy(n => n.TimeStamp)
                  .ToList();

        //CU6
        public IEnumerable<Noted> GetInvestigatedEventsPendingPenalty() =>
            Events
                .OfType<Noted>()
                .Where(n => n.IsInvestigatedPendingPenalty())
                .OrderBy(n => n.TimeStamp)
                .ToList();
    }
}
