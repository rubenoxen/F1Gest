# F1Gest - ISW Project

![.NET](https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4.svg)
![IDE](https://img.shields.io/badge/IDE-Visual_Studio-blue.svg)
![Grade](https://img.shields.io/badge/Grade-Pending-lightgrey.svg)
![Course](https://img.shields.io/badge/Course-Software_Engineering_(ISW)-blue.svg)
![University](https://img.shields.io/badge/University-UPV-red.svg)

## Overview
**F1Gest** is a desktop application developed in C# (.NET Framework 4.7.2) using Visual Studio, Windows Forms, and Entity Framework 6. It was created as the final group project (Team 1) for the **Software Engineering (Ingeniería del Software)** course in the 3rd year of the Computer Engineering degree at the Universitat Politècnica de València (UPV).

The project applies a strict 3-layer architecture (Presentation, Business Logic, and Persistence), domain-driven object design, automated NUnit testing, and collaborative Git branching workflows via Azure DevOps.

*Note: Final grade pending.*

## Features
- **Driver Management (CU1–CU2):** Register new drivers and manage team contracts with date validity checks and roles (`Main`, `Secondary`, `Reserve`, `Equal`).
- **Race Registration (CU3):** Enroll and withdraw drivers for upcoming races while enforcing active contracts and the maximum of two drivers per team per race.
- **Race Events & Incidents (CU4):** Record race events and steward-noted incidents (`Collision`, `OffTrack`, `OutsideOvertake`) linked to multiple participating drivers.
- **Steward Review & Investigation (CU5–CU6):** Review pending noted incidents, escalate them to investigation, or close investigations with no further action.
- **Penalty Management & Reporting (CU7–CU8):** Apply race penalties (`FiveSeconds`, `TenSeconds`, `DropPosition`, `PitLaneThrought`, `SAndG`, `MonetaryFine`, `Disqualification`) to drivers or teams and list all penalized drivers per race.

## Tech Stack
- **Language:** C# (.NET Framework 4.7.2)
- **UI Framework:** Windows Forms (`F1GestGUI`)
- **ORM & Persistence:** Entity Framework 6.5.2 (Code First, Repository & Unit of Work patterns)
- **Database:** SQL Server Express LocalDB
- **Testing:** NUnit (75 object design unit tests + 30 persistence integration tests)
- **IDE & Version Control:** Visual Studio, Git & Azure DevOps

## Project Structure
The solution (`F1Gest.sln`) is organized into a clean 3-layer architecture:
- **Presentation (`F1GestGUI`):** Windows Forms UI inheriting from `F1GestFormBase`, communicating exclusively through `IF1GestService` and handling `ServiceException`.
- **Business Logic (`F1GestLib/BusinessLogic`):** Domain entities (`partial class`) implementing business rules and constructors, plus the service facade (`IF1GestService` / `F1GestService`).
- **Persistence (`F1GestLib/Persistence`):** Entity properties, Data Annotations, `IDAL` / `EntityFrameworkDAL`, and `F1GestDbContext` with Fluent API mappings.
- **Testing (`F1GestObjectDesignTest`, `F1GestPersistenceTests`, `DBTest`):** Automated unit and persistence integration test suites plus a database seeding console app.
