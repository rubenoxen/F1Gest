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
            Status = ResultStatus.None;
        }
        public Participation(Contract Contract, Race Race) : this()
        {
            Contract = contract;
            Race = race;
        }
    }
}
