# DVLD - Driving Licence Management System (Desktop)

A Windows Forms desktop application for the day-to-day work of a vehicle licensing office: registering people and drivers, taking local and international licence applications, running the three-stage driving test cycle, and issuing, renewing, replacing, detaining and releasing licences. It also covers the back office around that: user accounts, application types and test types.

Three projects, layered: a WinForms presentation layer, a business layer that owns the objects and the rules, and a data access layer that talks to SQL Server with ADO.NET.

## Stack

| Item | Value |
| --- | --- |
| Language | C# |
| UI | Windows Forms (.NET Framework) |
| Target framework | .NET Framework 4.8 (all three projects) |
| Output | `WinExe`, assembly `DVLD` |
| Projects | `DVLD` (presentation), `DVLD_Bussniss` (business), `DVLD_DataLayer` (data access) |
| Data access | ADO.NET, inline SQL with named parameters (`SqlCommand` + `Parameters.AddWithValue`) |
| Database | SQL Server (schema not included in this repository, see [Database](#database)) |

The presentation layer never touches ADO.NET. Every read and write goes through a business object (`clsPerson`, `clsUser`, `clsLicense`, `clsApplication`, `clsTestAppointment`, `clsDetainedLicense`, `clsInternationalLicense`, ...), which calls a data-layer class, which opens the connection and runs one parameterized command.

## Structure

```
DVLD.sln                      three projects, DVLD is the startup project
README.md
App.config                    presentation config (no connection string here)

DVLD/                         presentation layer (this folder's top level)
  Program.cs                  entry point, starts frmLogin
  Form1.cs                    frmMain, the menu after login
  Login/                      frmLogin: credential check, remember me, failed-attempt counter
  Pepole/                     people (sic): list, add/edit, show, find, person card controls
  User/                       user accounts: list, add/edit, change password, info, user card
  Drivers/                    driver list with active licence count
  Applications/               local applications, renew, replace lost/damaged, release detained,
                              international applications, application types
  Tests/                      test appointments, schedule, take test, test types
  Licenses/                   issue first licence, licence info, detain, licence history,
                              local and international licence controls
  Global Class/               clsGlobal (current user, remember-me), clsUtil (GUID file names,
                              image copy), clsValidatoin (email and number checks)
  Resources/, Icons/          images used by the forms

DVLD_Bussniss/                business layer, 14 classes
  clsApplication, clsApplicationTypes, clsCountry, clsDetainedLicense, clsDriver,
  clsInternationalLicense, clsLicense, clsLicenseClass, clsLocalDrivingLicenseApplication,
  clsPerson, clsTest, clsTestAppointment, clsTestType, ClsUser

DVLD_DataLayer/               data access layer, 14 classes + connection settings
  DataAccesss.cs              clsDataAccessSettings.ConnectionString (edit this to point at your server)
  clsApplication, clsCountryData, clsDetainedLicense, clsDriver, clsInternationalLicense,
  clsLicense, clsLicenseClass, clsLocalDriverLicenseApplication, clsPersonData, clsTest,
  clsTestAppointment, clsTestType, clsUserData, ApplicationType
```

Counts: 31 form classes and 10 user controls in the presentation layer (30 of the forms are reachable from the menu; `frmFindPerson` is not wired to anything yet), 14 business classes, and 15 data-layer classes (one of which only holds the connection string). The data layer issues 92 ADO.NET commands, all of them parameterized.

Naming is inconsistent in places and worth knowing before you dig in: the project is `DVLD_Bussniss` but its namespace is `DVLD_Business`; the data layer's namespace is `DVLD_DataAccess`; the settings file is `DataAccesss.cs`. Folder names such as `Pepole` and `Rlease Detained License` are typos carried through the project.

## Database

**No database script is included.** There is no `.sql` file, no `.bak`, no migration, so a clean clone cannot create the database it needs. You have to supply a SQL Server database called `DVLD` whose tables, columns and views match what the data layer queries.

Tables the code reads and writes:

```
People              Users               Countries           Applications
ApplicationTypes    LicenseClasses      LocalDrivingLicenseApplications
Licenses            Drivers             TestTypes           TestAppointments
Tests               DetainedLicenses    InternationalLicenses
```

Views the code queries by name (these must exist too, or the list screens fail):

```
LocalDrivingLicenseApplications_View    Drivers_View
ApplicationsList_View                   TestAppointments_View
detainedLicenses_View
```

Column names are visible in the data layer: `People` is read with `PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath` and joined to `Countries` on `NationalityCountryID = CountryID`; `Applications` carries `ApplicationStatus` (1 New, 2 Cancelled, 3 Completed) and `LastStatusDate`. Foreign keys are implied by the joins, not declared anywhere in the repository, so any constraints and check rules are up to whoever builds the schema.

## How to run

1. Windows with Visual Studio 2022 or later and the **.NET desktop development** workload, plus the .NET Framework 4.8 targeting pack.
2. Clone the repository and open `DVLD.sln`. All three projects load; `DVLD` is the startup project.
3. Have a SQL Server instance reachable as `.` (the local default instance) and create the `DVLD` database with the schema described above.
4. If your instance differs, edit the connection string in `DVLD_DataLayer/DataAccesss.cs`:

   ```csharp
   public static string ConnectionString =
       "Server=.;Database=DVLD;Integrated Security=True;TrustServerCertificate=True;";
   ```

   It uses Windows authentication, so the account running the app needs access to that database. There is no password in the repository and no connection string in any `App.config`.
5. Build and run. The login form asks for a user name and password that must exist in `Users`, and the account must be marked active.
6. First run:
   - The login form registers a Windows Event Log source called `DVLD_LoginA` in the Application log, which needs one elevated run (or the source created beforehand). Without it, the login form throws on load.
   - Person photos are copied to `D:\DVLD-People-Images\`, a path hardcoded in `Global Class/clsUtilcs.cs`. That drive and folder must exist and be writable, or saving a person with a photo fails.

## Main features

**People and drivers**
- Person records with national number, names, date of birth, gender, nationality, phone, email, address and photo; duplicate national numbers are rejected.
- Photos are copied into the images folder under a GUID name; replacing or removing a photo deletes the old file.
- Driver list with the number of active licences per driver, backed by `Drivers_View`.

**Local driving licence applications**
- New application for a licence class, with the applicant picked through the person card.
- Rejected when the person already has an active application for that class, or already holds a licence of that class.
- Applications can be edited, cancelled or deleted only while their status is New; cancel and complete both write `LastStatusDate`.
- Application card shows type, status, fees, applicant and the user who created it.

**Tests**
- Vision, written and street tests, scheduled per application.
- Test order is enforced: the written test cannot be scheduled before vision is passed, the street test before written.
- A person cannot hold two active appointments for the same test; a locked appointment (test already sat) cannot be edited.
- A passed test cannot be retaken; a retake creates a separate retake-test application and links it to the appointment.
- Saving a test inserts the result and sets `IsLocked = 1` on the appointment in the same SQL batch, so an appointment cannot be reused after a result is recorded.
- A test result cannot be changed after it is saved; the pass/fail radios are hidden when a result exists.

**Licence issue, renew, replace, detain, release**
- Issue a local licence for the first time: requires all three tests passed and no active licence for that class; creates the driver record if the person does not have one yet, then marks the application Completed.
- Renew: requires an expired but active licence; creates the renewal application and the new licence, then deactivates the old one. New expiry comes from the licence class validity length.
- Replace a lost or damaged licence: requires an active licence; the reason is stored on the new licence, and the old one is deactivated.
- Detain a licence with a fine amount: requires an active licence that is not already detained.
- Release a detained licence: requires a detained licence; creates the release application and records who released it, when, and against which application.
- Fees are read from the application types, test types and licence classes tables, not hardcoded; totals are computed per operation (application fee plus class fee, or release fee plus fine).

**International licences**
- Issue an international licence from a local one: requires a class 3 local licence and no active international licence for that driver.
- Separate list and info views, plus international licence history per driver.

**Administration**
- User accounts linked to a person, with an active flag, unique user name and password change.
- Application types and test types: list and edit titles, descriptions and fees.
- Licence history per person, and info cards for local and international licences.

## Security: what is and is not in place

In place:
- Every SQL statement is parameterized (92 commands, 227 parameter bindings, no user input concatenated into SQL), so the query layer is not exposed to SQL injection.
- No credentials in the repository: the connection string uses integrated security, and no `App.config` holds a connection string, password or key.
- Every record that changes state stores `CreatedByUserID`, so there is an audit trail of which user created each application, appointment, test, licence, detain and release.
- Login successes and failures are written to the Windows Event Log under the `DVLD_LoginA` source.

Not in place:
- Passwords are stored and compared as plain text. `Users.Password` holds the password, the login query is `WHERE Username = @Username and Password = @Password`, and the user forms load the stored value back into a text box. There is no hashing or salting anywhere in the three projects.
- "Remember me" writes the password to the registry in plain text (`HKEY_CURRENT_USER\SOFTWARE\DVLD`).
- There is no account lockout. The login form counts failures in a local variable and closes the application after the fourth failure; restarting the app resets the count, and nothing is stored per account.
- There are no roles or permissions. Any logged-in user can open user management, delete users and change any account's password.
- Validation lives in the forms only. The business layer saves whatever it is given, so anything calling it directly bypasses the checks.

## Status

Finished: the full licence lifecycle end to end (application, three tests, issue, renew, replace, detain, release, international licence) with the business rules above enforced, plus people, drivers, users and the two lookup tables. The three layers are wired the way they should be: forms call business objects, business objects call data-layer classes, and only the data layer knows about SQL Server.

Not finished:
- The database schema is not in the repository, so the app cannot run from a clean clone until someone creates the `DVLD` database with the tables and views listed above.
- Multi-step operations are not transactional. Renew, replace and release each save an application and then a second record, with no `SqlTransaction` anywhere, so a failure halfway leaves an application row behind. `clsLicense.Replace` throws on a failed save while `clsLicense.RenewLicense` returns null, so the two report failure differently.
- Data-layer methods swallow exceptions and return `-1` or `false` (the logging is commented out), so a database error reaches the user as "Failed to save" with no detail.
- Security work listed above: password hashing, a real lockout, roles, and validation that does not depend on the UI.
- Some dead code: `clsUserData.ChangePassword` is broken (its `@Password` parameter is commented out, so the update cannot run) and is never called; password changes go through `UpdateUser` instead. `clsLocalDrivingLicenseApplication.cs` still carries a large block of commented-out class stubs at the top. `clsDriver.AddNewDriver` uses `@@IDENTITY` where the rest of the layer uses `SCOPE_IDENTITY()`.
