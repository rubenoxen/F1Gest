using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Penalty
    {
        public Penalty() { }
        
        public Penalty(PenaltyApplication Application, Boolean ServedDuringRace, PenaltyType Type, Noted NotedEvent, Participation Participation)
        {
            this.Application = Application;
            this.ServedDuringRace = ServedDuringRace;
            this.Type = Type;
        }
}
