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

        // CU 5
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

        // CU 6 y CU 7
        public bool IsInvestigatedPendingPenalty()
        {
            return Investigated == UnderInvestigation.Yes && Penalty == null;
        }

        public bool IsParticipantInvolved(Participation participation)
        {
            return participation != null && InvolvedParticipants.Any(p => p.Id == participation.Id);
        }

        public void AssignPenalty(Penalty penalty)
        {
            this.Penalty = penalty;
            penalty.NotedEvent = this;

            if (penalty.Participation?.Penalties != null && !penalty.Participation.Penalties.Contains(penalty))
            {
                penalty.Participation.Penalties.Add(penalty);
            }
        }
    }
}