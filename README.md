# Gym Membership System

PROG36944 final project. An MVC app for a gym with 3 branches. Staff can manage members, trainers and rooms, book personal training appointments, and record if the member showed up or not. The SSRS reports use this data (trainer revenue, lost revenue from no-shows/cancellations).

## Architecture

We went with Option B (Complex MVC)

Controller -> Service -> Repository -> AppDbContext (EF Core, SQL Server LocalDB)

- Controllers only call services and show messages
- Services have the business rules
- Repositories do the database stuff (async)
- Everything is registered in Program.cs with AddScoped

## Entities and relationships

- Member
  - name, membership type (Student/Basic/Standard/Premium), fee, join date, status (Active/Frozen/Cancelled)
- PersonalTrainer
  - name, session fee
- Location
  - branch + room
- Appointment
  -  member, trainer, location, date, status (Scheduled/Completed/No-Show/Cancelled)

Relationships (all one-to-many):
- Member -> Appointments
- PersonalTrainer -> Appointments
- Location -> Appointments

## Workflows

1. Booking
  - go to a member, click Book Appointment, pick a trainer, room and time. It gets saved as Scheduled.
2. After the session
  - open the appointment and mark it Completed, No-Show or Cancelled.
3. Membership
  - freeze, reactivate or cancel a member. Freezing/cancelling also cancels their upcoming appointments.

## Business rules

1. Only active members can book (frozen/cancelled members get an error)
2. No double booking: a trainer, room or member can't have two sessions at the same time (sessions are 1 hour)
3. The membership fee is set automatically from the membership type

Other checks: you can't book in the past, only scheduled appointments can be changed, and you can't delete members/trainers/rooms that have appointments (because the reports need that history).

## How to run

1. Open the .sln in Visual Studio
2. Package Manager Console -> `Update-Database`
   - This creates `GymMembershipDB` in LocalDB with the sample data (9 rooms, 10 trainers, 150 members, 600 appointments)
   - If you already made `GymMembershipDB` by hand using the SQL scripts, delete it first
3. Run it

## Tests

Babar wrote the unit tests in GymMembershipSystem.UnitTests (MSTest + Moq). There are 39 tests. The repositories are mocked, so the tests don't need the database.
 
- Services (27 tests)
  - Booking (valid booking, inactive member, trainer/room/member double booking, booking in the past), rescheduling, marking Completed/No-Show/Cancelled, can't complete a future session, can't delete a finished appointment, fee set from membership type, freeze/reactivate/cancel membership, can't delete members/trainers/rooms with appointment history, no duplicate rooms
- Controllers (12 tests)
  - Index and Details return the right view, and Details with a bad id returns NotFound
 
To run them: Test -> Run All Tests in Visual Studio.

## Reports

Daniel made 3 SSRS reports. They all use the GymMembershipDB database.
 
- Trainer Revenue
  - How much each trainer brought in from their appointments. Parameters: one or more trainers, start date, end date
- Lost Revenue
  - How much each trainer lost the gym from No-Shows and Cancelled appointments. Parameters: start date, end date
- Member Sign-Ups
  - How many members signed up each month and how much those new sign-ups made. Parameters: start date, end date

## Contributions

- Andres and Sam: workflows and business rules
- Daniel: reports
- Babar: automated testing
