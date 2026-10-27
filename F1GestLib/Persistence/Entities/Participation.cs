using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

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

        public DateTime? RaceTime { 
            get; set;
        }

        public ResultStatus Status{
            get; set;
        }

        [Required]
        public virtual Contract Contract {  
            get; set;
        }

        [Required]
        public virtual Race Race
        {
            get; set;
        }

        public virtual ICollection<Event> Events
        {
            get; set;
        }

        public virtual ICollection<Penalty> Penalties
        {
            get; set;
        }
    }   
}
