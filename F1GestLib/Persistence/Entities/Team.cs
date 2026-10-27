using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace F1Gest.Entities
{
    public partial class Team
    {
        public String Headquarter {
            get; set; 
        }

        [Key]
        public String Name {
            get; set; 
        }

        public String TeamPrincipal {
            get; set; 
        }

        public virtual ICollection<Contract> Contracts {  
            get; set; 
        }
        
    }
}
