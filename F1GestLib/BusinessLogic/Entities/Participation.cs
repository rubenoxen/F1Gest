using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Participation
    {

        public Participation()
        {
            Events = new List<Event>();
            Penalties = new List<Penalty>();
        }
        public Participation(int FinalRacePosition, int Points, DateTime RaceTime, ResultStatus Status, Contract Contract, Race Race)
        {
            this.FinalRacePosition = FinalRacePosition;
            this.Points = Points;
            this.RaceTime = RaceTime;
            this.Status = Status;
        }
    }
}
