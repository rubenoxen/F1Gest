using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    punlic partial class Team
    {
        public String Headquarter {
            get; set; 
        }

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
