using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Noted
    {
        public Noted() : base()
        {
            Investigated = UnderInvestigation.None;
        }

        public Noted(string description, int lap, DateTime timeStamp, IncidentType incidentType, Race race)
            : base(description, lap, timeStamp, race)
        {
            this.IncidentType = incidentType;
            this.Investigated = UnderInvestigation.None;
        }

        public bool IsPendingReview()
        {
            return Investigated == UnderInvestigation.None;
        }

        public void Review(bool mustInvestigate)
        {
            if (mustInvestigate)
                Investigated = UnderInvestigation.Yes;
            else
                Investigated = UnderInvestigation.NotNecessary;
        }
    }
}