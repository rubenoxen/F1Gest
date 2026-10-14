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
    }
}
