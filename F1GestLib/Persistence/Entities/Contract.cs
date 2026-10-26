using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace F1Gest.Entities
{
    public partial class Contract
    {
        public int Id {
            get;
            set; 
        }

        public DateTime EndContract {
            get; 
            set; 
        }

        public DriverRole Role { 
            get; 
            set;
        }

        public DateTime Start { 
            get;
            set; 
        }
        [Required]
        public virtual Driver Driver {
            get; 
            set;
        }
        [Required]
        public virtual Team Team { 
            get; 
            set; 
        }

        public virtual ICollection<Participation> Participations {
            get; 
            set;
        }
    }
}
