# Employment Management System

Web application for managing employees: HR records, leave, absences, payroll, time tracking and a dashboard. Built as a learning project with ASP.NET Core MVC, a three-layer architecture and PostgreSQL, deployed on Railway.

> All data shown in the online demo is fictitious.

## Features

- **Employees**: create, edit, archive (no hard delete), filter by status (active / archived / all) and search by name, position or department
- **Departments**: create, edit, delete (refused while employees still belong to it)
- **Hierarchy**: each employee can have a direct supervisor (no loops, validated server-side; an employee with active subordinates cannot be archived), an organisation chart and a "My team" page showing direct reports, pending leave and monthly absences
- **Leave**: requests with date validation and overlap detection, paid-leave balance (15 working days per year, approved and pending requests both count). Approval or refusal by an admin or by the employee's direct supervisor (nobody can decide their own request); employees can cancel their own pending requests
- **Absences**: recorded by an admin (type, duration 0 to 24 h, no future dates, no duplicates), can be marked as justified
- **Payroll**: monthly payroll generation per employee (gross = annual salary / 12, deduction for approved unpaid leave), one payroll per employee per month
- **Time tracking**: employees record their own working hours, admins can record or correct for anyone; lateness and overtime are computed from the planned schedule (09:00, 8 h per day); filters by employee and period with totals
- **Training**: admins manage a training catalogue (create, edit, activate or deactivate); employees enrol themselves, see their trainings and mark them as completed
- **Dashboard**: overview for admins, personal view for employees
- **Authentication and roles**: ASP.NET Core Identity with two roles, `Admin` and `Employe`; accounts are created by an admin and linked to an employee record. Employees see their own data; supervisors also see their team's leave requests (rights derived from the hierarchy, not from a role)
- **Employee hierarchy**: each employee can have a supervisor (no loops, validated server-side), org chart page, “My team” page.
- **Leave approval**: the admin or the employee’s direct supervisor can approve or reject a request. Nobody can decide their own request.

## Tech stack
 - ASP.NET Core MVC (.NET 10)
- Entity Framework Core with Npgsql (PostgreSQL)
- ASP.NET Core Identity
- Bootstrap 5, Razor views
- Docker, deployed on Railway
  

## Architecture

```
EmploymentManagement.sln
├── EmploymentManagement.Data     Entities, DbContext, migrations
├── EmploymentManagement.BLL      Services, business rules, helpers
└── EmploymentManagementSystem    Web layer: controllers, view models, views
```

- Controllers stay thin: they validate input, call a service and choose the view.
- Services hold the business rules and return a result tuple such as `(bool Succes, string? Erreur)`.
- Values that can be recomputed (leave balance, lateness, overtime) are never stored. The only exception is the monthly payroll snapshot.
- Sensitive values come from the server, never from the form (for example an employee's id when recording time).
- Access rules that depend on the hierarchy (who can approve a leave request) are enforced in the services, not in the views.

## Run locally

Prerequisites: .NET 10 SDK,PostgreSQL

1. Clone the repository.
2. Create an empty PostgreSQL database.
3. Store the connection string and the initial admin account in **User Secrets** (never commit them):

   ```
   cd EmploymentManagementSystem
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=<db>;Username=<user>;Password=<password>"
   ```

   Also set the initial admin credentials expected by `Seed/IdentitySeeder.cs`.

4. Run the application. Migrations are applied automatically at startup and the roles and the admin account are seeded.

   ```
   dotnet run
   ```

## Deployment (Railway)

- The `Dockerfile` at the repository root builds and runs the web project; the container listens on the `PORT` variable provided by Railway.
- Add a PostgreSQL service in the same Railway project and reference its variables in the web service (for example `${{Postgres.PGHOST}}`).
- Set the connection settings and the admin credentials as service variables. Use a strong, unique admin password.
- Every push to the tracked branch triggers a new build. Migrations run at startup, so the migration files must be committed.



## Known limitations

- Payroll has no recalculation, prorating or public holiday handling.
- Only pending leave requests can be cancelled; approved leave cannot be cancelled yet.
- Time tracking is manual only (no clock-in buttons), and shifts crossing midnight are not supported.
- Training has no sessions, dates, capacity or approval step; self-enrolment only.
- No password change or reset, and no email notifications.
- Some validation and error messages are still in French while the views are in English.



## Roadmap

- Payslips as PDF and payroll export
- Audit log for sensitive actions
- Password change and reset
- Notifications for leave requests and decisions
- Recruitment, performance reviews, expense reports
- Translate remaining messages to English

