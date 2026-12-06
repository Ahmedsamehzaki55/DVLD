# DVLD - Driving Licence Management System (Desktop)

A Windows Forms desktop application for the day-to-day work of a vehicle licensing office: registering people and drivers, taking local and international licence applications, running the three-stage driving test cycle, and issuing, renewing, replacing, detaining and releasing licences. It also covers the back office around that: user accounts, application types and test types.

Built as a three-project layered solution. **This repository contains the presentation layer only** (see [Status](#status)).

## Stack

| Item | Value |
| --- | --- |
| Language | C# |
| UI | Windows Forms (.NET Framework) |
| Target framework | .NET Framework 4.8 (`TargetFrameworkVersion v4.8`) |
| Output | `WinExe`, assembly `DVLD` |
| Solution | `DVLD.sln` - three projects: `DVLD` (this repo), `DVLD_Bussniss` (business layer), `DVLD_DataLayer` (data access) |
| Database | SQL Server (schema not included in this repository) |

The forms never touch ADO.NET. Every read and write goes through business objects (`clsPerson`, `clsUser`, `clsLicense`, `clsApplication`, `clsTestAppointment`, `clsDetainedLicense`, `clsInternationalLicense`, ...) that live in the business layer.

## Structure

Project files sit at the repository root. `DVLD.sln` opens `DVLD.csproj`.

```
DVLD.sln / DVLD.csproj      solution and presentation project
Program.cs                  entry point, starts frmLogin
Form1.cs                    frmMain - the main menu after login
App.config                  runtime config (no connection string here)

Login/                      frmLogin - credential check, remember me, failed-attempt counter

Pepole/                     people (sic: folder name)
  frmListPepole             list, filter, add/edit/delete people
  frmAddUpdatePerson        add/edit person, photo, validation
  frmShowPersonInfo         person card window
  frmFindPerson             find-person dialog (not opened anywhere yet)
  Controls/                 cntrlPersonCard, cntrlPersonCardWithFilter

User/                       user accounts
  frmListUsers, frmAddUpdateUser, frmChangePassward, frmUserInfo, ctrlUserCard

Drivers/                    frmListDrivers - drivers and their active licence count

Applications/
  LocalDriverLicense/       frmListLocalDrivingLicesnseApplications, frmAddUpdateLDL,
                            frmLocalDrivingLicenseApplicationInfo, DrivindLicenseApplicationInfo
  International License/    frmNewInternationalLicenseApplication, frmListInternationalLicesnseApplications
  Renew Local License/      frmRenewLocalDrivingLicenseApplication
  Replace Lost Or Damage/   frmReplaceLostOrDamagedLicenseApplication
  Rlease Detained License/  frmListDetainedLicenses, frmReleaseDetainedLicenseApplication
  ApplicationsTypes/        frmListApplicationTypes, frmEditApplicationType
  control/                  ctrlApplicationInfo

Tests/
  frmListTestAppointments, frmScheduleTest, frmTakeTest
  Test Type/                frmListTestType, frmEditTestType
  Controls/                 crlScheduleTest, ctrlSecheduledTest

Licenses/
  Local Licenses/           frmIssueDriverLicenseFirstTime, frmShowLicenseInfo,
                            Control/ctrlDriverLicenseInfo, Control/ctrlDriverLicenseInfoWithFilter
  International Licenses/   frmShowInternationalLicenseInfo,
                            Control/ctrlDriverInternationalLicenseInfo
  Detain License/           frmDetainLicenseApplication
  Controls/                 ctrlDriverLicenses (local + international history grids)
  frmShowPersonLicenseHistory

Global Class/               clsGlobal (current user, remember-me), clsUtil (GUID file names,
                            image copy), clsValidatoin (email and number checks)
Resources/, Icons/          images and icons used by the forms
```

31 form classes and 10 user controls. 30 of the forms are reachable from the menu; `frmFindPerson` is not wired to anything yet.

## Main features

**People and drivers**
- Person records with national number, names, date of birth, gender, nationality, phone, email, address and photo; duplicate national numbers are rejected.
- Photo files are copied into a local images folder under a GUID name.
- Drivers list with the number of active licences per driver.

**Local driving licence applications**
- New application for a licence class, with the applicant picked through the person card.
- Rejected when the person already has an active application for that class, or already holds a licence of that class.
- Applications can be edited, cancelled or deleted only while their status is New.
- Application card shows type, status, fees, applicant and the user who created it.

**Tests**
- Vision, written and street tests, scheduled per application.
- Test order is enforced: the written test cannot be scheduled before vision is passed, the street test before written.
- A person cannot hold two active appointments for the same test; a locked appointment (test already sat) cannot be edited.
- A passed test cannot be retaken; a retake automatically creates a separate retake-test application and links it to the appointment.
- Taking a test records pass/fail and notes; the result cannot be changed afterwards.

**Licence issue, renew, replace, detain, release**
- Issue a local licence for the first time: requires all three tests passed and no active licence for that class.
- Renew: requires an expired but active licence; the new expiry comes from the licence class validity length.
- Replace a lost or damaged licence: requires an active licence; the reason is stored on the new licence.
- Detain a licence with a fine amount: requires an active licence that is not already detained.
- Release a detained licence: requires a detained licence; total is the release application fee plus the fine.
- Fees are read from the application types and licence classes tables and totalled on screen.

**International licences**
- Issue an international licence from a local one: requires a class 3 local licence and no active international licence.
- Separate list and info views for international licences.

**Administration**
- User accounts linked to a person, with active/inactive flag, unique user name and password change.
- Application types and test types: list and edit titles, descriptions and fees.
- Licence history per person, and per-licence info cards for local and international licences.

## How to run

1. Windows with Visual Studio (2022 or later) and the **.NET desktop development** workload, plus the .NET Framework 4.8 targeting pack.
2. Clone the repository and open `DVLD.sln`.
3. Add the two missing projects. The solution and the project reference expect them as siblings of the repository folder:
   - `..\DVLD_Bussniss\DVLD_Bussniss.csproj`
   - `..\DVLD_DataLayer\DVLD_DataLayer.csproj`

   Put those folders next to this one, or remove the broken references and add your own copies.
4. Create the SQL Server database and point the data layer's connection string at it. The connection string is not part of this repository.
5. Set `DVLD` as the startup project and run. The login form asks for a user name and password that must exist in the users table.
6. First run notes:
   - The login form registers a Windows Event Log source called `DVLD_LoginA` under the Application log, which needs an elevated first run (or the source must be created beforehand).
   - Person photos are written to `D:\DVLD-People-Images\` - a path hardcoded in `Global Class/clsUtilcs.cs` - so that drive and folder must be writable.

## Status

The presentation layer is complete enough to walk the whole licence lifecycle end to end, but **this repository does not build on its own**: the business layer and the data access layer it references live outside the repository, and no database script is included. Security hardening is also unfinished - passwords are handled as plain text by these forms (the login and user forms compare and display the stored value directly), the failed-login counter only closes the application and resets on restart, and there is no role or permission check, so any logged-in user can open user management and change any account. Passwords, lockout and authorization are the first things to fix.
