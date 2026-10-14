using System;
using System.Collections.Generic;

namespace F1Gest.Entities
{
    public partial class F1Championship
    {
        public int Year 
        { 
            get; 
            set; 
        }

        public string Regulation 
        { 
            get; 
            set; 
        }

        public virtual ICollection<Race> Races 
        { 
            get; 
            set; 
        }
    }
}