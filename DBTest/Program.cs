using F1Gest.Entities;
using F1Gest.Persistence;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_DBTest
{
    internal class Program
    {
        static void Main(string[] args)
        {

            try
            {
                new Program();
            }
            catch (Exception e)
            {
                printError(e);
            }
            Console.WriteLine("\nPulse una tecla para salir");
            Console.ReadLine();
        }

        static void printError(Exception e)
        {
            while (e != null)
            {
                if (e is DbEntityValidationException)
                {
                    DbEntityValidationException dbe = (DbEntityValidationException)e;

                    foreach (var eve in dbe.EntityValidationErrors)
                    {
                        Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                            eve.Entry.Entity.GetType().Name, eve.Entry.State);
                        foreach (var ve in eve.ValidationErrors)
                        {
                            Console.WriteLine("- Property: \"{0}\", Value: \"{1}\", Error: \"{2}\"",
                                ve.PropertyName,
                                eve.Entry.CurrentValues.GetValue<object>(ve.PropertyName),
                                ve.ErrorMessage);
                        }
                    }
                }
                else
                {
                    Console.WriteLine("ERROR: " + e.Message);
                }
                e = e.InnerException;
            }
        }

        Program()
        {
            IDAL dal = new EntityFrameworkDAL(new F1GestDbContext());

            CreateSampleDB(dal);
            PrintSampleDB(dal);
        }


        private void CreateSampleDB(IDAL dal)
        {
            dal.RemoveAllData();

            Console.WriteLine("CREANDO LOS DATOS Y ALMACENANDOLOS EN LA BD");
            Console.WriteLine("===========================================");

            Console.WriteLine("\n// CREACIÓN DE UN CAMPEONATO");
            F1Championship f12026 = new F1Championship("https://www.fia.com/regulation/category/110", 2026);
            dal.Insert<F1Championship>(f12026);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DE CIRCUITO");
            Circuit cAlbert = new Circuit("Australia", 5.303, "Albert Park");
            dal.Insert<Circuit>(cAlbert);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DE CARRERA");
            Race rAlbert = new Race(new DateTime(2026, 3, 8), 58, f12026, cAlbert);
            dal.Insert<Race>(rAlbert);
            dal.Commit();

            //datos de TestData.cs

            Console.WriteLine("\n// CREACIÓN DE CIRCUITO");
            Circuit cShangai = new Circuit("Shangai", 5.303, "Shangai");
            dal.Insert<Circuit>(cShangai);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DE CARRERA");
            Race rShangai = new Race(new DateTime(2026, 3, 8), 58, f12026, cShangai);
            dal.Insert<Race>(rShangai);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DE EQUIPO");
            Team tRedBull = new Team("Austria", "Red Bull Racing", "Laurent Mekies");
            dal.Insert<Team>(tRedBull);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DE CONDUCTOR");
            Driver dVerstappen = new Driver("VER", "Max Verstappen", "Holandés", 3);
            dal.Insert<Driver>(dVerstappen);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DE CONTRATO");
            Contract cVerstappen = new Contract(new DateTime(2026, 12, 31), DriverRole.Main, new DateTime(2026, 1, 1), dVerstappen, tRedBull);
            dal.Insert<Contract>(cVerstappen);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DE PARTICIPACIÓN");
            Participation partVerstappen = new Participation(cVerstappen, rAlbert);
            dal.Insert<Participation>(partVerstappen);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DE EVENTOS");
            Event evStart = new Event("Inicio de carrera", 0, new DateTime(2026, 3, 8, 15, 0, 0), rAlbert);
            evStart.AddParticipant(partVerstappen);
            dal.Insert<Event>(evStart);

            Event evLap1 = new Event("Paso por meta", 1, new DateTime(2026, 3, 8, 15, 1, 30), rAlbert);
            evLap1.AddParticipant(partVerstappen);
            dal.Insert<Event>(evLap1);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DE EVENTO ANOTADO");
            Noted notVerstappen = new Noted("Salida de pista de Verstappen", 12, new DateTime(2026, 3, 8, 15, 20, 0), IncidentType.OffTrack, rAlbert);
            notVerstappen.AddParticipant(partVerstappen);
            notVerstappen.Investigated = UnderInvestigation.Yes;
            dal.Insert<Noted>(notVerstappen);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DE PENALIZACIÓN");
            Penalty pen5s = new Penalty(PenaltyApplication.Driver, PenaltyType.FiveSeconds, notVerstappen, partVerstappen);
            pen5s.ServedDuringRace = true;
            dal.Insert<Penalty>(pen5s);
            dal.Commit();
        }


        private void PrintSampleDB(IDAL dal)
        {
            Console.WriteLine("\n\nMOSTRANDO LOS DATOS DE LA BD");
            Console.WriteLine("============================\n");

            F1Championship f12026 = dal.GetAll<F1Championship>().FirstOrDefault();
            Console.WriteLine("Campeonato: " + f12026.Year + " - " + f12026.Regulation);

            Console.WriteLine("\nCarreras:");
            foreach (Race r in f12026.Races)
            {
                Console.WriteLine("   Race number: " + r.Id + " Circuit: " + r.Circuit.Name + " in " + r.Circuit.Country + " on " + r.Date);
                foreach (Participation p in r.Participations)
                {
                    Console.WriteLine("      Participation: " + p.Contract.Driver.Code + " in team " + p.Contract.Team.Name);
                    foreach (Event e in p.Events)
                    {
                        Console.WriteLine("         Event: " + e.Description + " at lap " + e.Lap + " on " + e.TimeStamp);
                        if (e is Noted)
                        {
                            Noted ne = (Noted)e;
                            Console.WriteLine("          IncidentType: " + ne.IncidentType);
                            foreach (Participation p2 in ne.InvolvedParticipants)
                            {
                                Console.WriteLine("               Involved participant: " + p2.Contract.Driver.Code);
                            }
                            if (ne.Investigated == UnderInvestigation.NotNecessary)
                                Console.WriteLine("            This event is not under investigation");
                            if (ne.Investigated == UnderInvestigation.Yes)
                                Console.WriteLine("            This event has been investigated");
                            if (ne.Penalty != null)
                            {
                                Penalty pen = ne.Penalty;
                                Console.WriteLine("               Penalty: " + pen.Type + " applied to " + pen.Participation.Contract.Driver.Code + " ServedDuringRace: " + pen.ServedDuringRace);

                            }
                        }
                    }

                }
            }
        }
    }

}