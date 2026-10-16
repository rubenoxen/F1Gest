using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Penalty
    {
        public Penalty() 
        { 
            ServedDuringRace = false;
        }

        public Penalty(PenaltyApplication application, PenaltyType type, Noted notedEvent, Participation participation) : this()
        {
            Application = application;
            Type = type;
            NotedEvent = notedEvent;
            Participation = participation;
        }
    }
}
