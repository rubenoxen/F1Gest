using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace F1Gest.Entities
{
    public partial class Penalty
    {

        public PenaltyApplication Application 
        {
            get; set;
        }

        public int Id
        {
            get; set;
        }

        public Boolean ServedDuringRace
        {
            get; set;
        }

        public PenaltyType Type 
        {
            get; set;
        }

        [Required]
        public virtual Noted NotedEvent
        {
            get; set;
        }

        [Required]
        public virtual Participation Participation
        {
            get; set;
        }
    }
}
