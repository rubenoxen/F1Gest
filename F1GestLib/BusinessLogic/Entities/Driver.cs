using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Driver
    {
        public Driver()
        {
            Contracts = new List<Contract>();
        }

        public Driver(string code, string name, string nationality, int number) 
        {
            this.Code = code;
            this.Name = name;
            this.Nationality = nationality;
            this.Number = number;

            Contracts = new List<Contract>();
        }

        public Contract GetActiveContract(DateTime date) =>
           Contracts.FirstOrDefault(c => c.IsActiveOn(date));

        public bool HasActiveContract(DateTime date) =>
            GetActiveContract(date) != null;

    }
}
