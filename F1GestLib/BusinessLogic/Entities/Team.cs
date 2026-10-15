using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    internal class Team
    {

        public Team()
        {
            Contracts = new List<Contract>();
        }
        public Team(string Headquarter, string Name, string TeamPrincipal)
        {
            this.Headquarter = Headquarter;
            this.Name = Name;
            this.TeamPrincipal = TeamPrincipal;
        }
}
