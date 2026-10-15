using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Participation
    {
        public int FinalRacePosition {  
            get; set; 
        }
        
        public int Id { 
            get; set; 
        }

        public int Points {
            get; set;
        }

        public DateTime RaceTime { 
            get; set;
        }

        public ResultStatus Status{
            get; set;
        }

        public virtual Contract Contract {  
            get; set;
        }

        public virtual Race Race
        {
            get; set;
        }

        public virtual ICollections<Event> Events
        {
            get; set;
        }

        public virtual ICollections<Penalty> Penalties
        {
            get; set;
        }
    }   
}
