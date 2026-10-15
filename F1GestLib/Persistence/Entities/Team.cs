using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    internal class Team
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

        public virtual ICollections<Contract> Contracts {  
            get; set; 
        }
        
    }
}
