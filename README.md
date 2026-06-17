# Authentication - Educational Administration System

A comprehensive C# ASP.NET Core web application for managing educational institutions with role-based authentication, student management, course administration, and staff coordination.

## 📋 Project Overview

This system is designed to streamline educational institution management by providing:
- **Role-Based Access Control** (Admin, Staff, Students)
- **Course & Semester Management**
- **Student Data Management**
- **Subject Assignment & Scheduling**
- **Event Calendar** for important dates and announcements
- **Secure Authentication** with ASP.NET Core Identity

## 🏗️ Technology Stack

- **Backend**: C# (.NET Core / ASP.NET Core)
- **Frontend**: HTML, CSS, JavaScript, Razor Templates
- **Database**: Entity Framework Core with SQL Server
- **Authentication**: ASP.NET Core Identity
- **UI Components**: Bootstrap 5, Font Awesome Icons
- **Calendar**: FullCalendar JavaScript Library

## ✨ Key Features

### Admin Dashboard
- **Home Dashboard** with event calendar and quick statistics
- **Student Management** - View, search, and edit student records
- **Course & Semester Management** - Create and organize academic structure
- **Subject Assignment** - Assign subjects to teachers
- **Batch Management** - Manage student batches and semester upgrades
- **Staff Management** - Oversee teaching staff
- **Library Management** - Resource administration
- **Dark Mode Support** for comfortable viewing

### Core Functionalities

#### Student Management
- Search students by semester or course
- View detailed student information
- Edit student records with guardian information
- Batch operations for semester upgrades

#### Course Structure
- Create courses with multiple semesters
- Define subjects for each semester
- Prevent duplicate course creation
- Organize academic curriculum

#### Subject Assignment
- Assign subjects to teachers
- Track teacher-subject relationships
- Manage course curriculum distribution

#### Event Calendar
- Add events by clicking on calendar dates
- Delete events with confirmation
- View all scheduled events
- Perfect for holidays, exams, and announcements

#### Semester Management
- Upgrade student semesters in bulk
- Select specific batches for upgrades
- Toast notifications for operation feedback
- Real-time status updates

### User Interface
- **Responsive Navbar** with quick access to all admin functions
- **User Profile Dropdown** with settings and logout
- **Notification Bell** (ready for integration)
- **Dark/Light Mode Toggle** for accessibility
- **Dropdown Menus** for organized navigation
- **Toast Notifications** for user feedback

## 🚀 Getting Started

### Prerequisites
- .NET 6.0 or higher
- SQL Server
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/PramodGelal/Authentication.git
   cd Authentication
   ```

2. **Install dependencies**
   ```bash
   dotnet restore
   ```

3. **Configure the database**
   - Update the connection string in `appsettings.json`
   - Run migrations:
   ```bash
   dotnet ef database update
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Access the application**
   - Open your browser and navigate to `https://localhost:5001`

## 📁 Project Structure

```
Authentication/
├── Controllers/
│   ├── AdminController.cs      # Admin functionalities
│   ├── StaffController.cs      # Staff management
│   └── ...
├── Views/
│   ├── Admin/                  # Admin views
│   ├── Shared/
│   │   └── _Admin.cshtml       # Admin layout
│   └── ...
├── Models/                     # Data models
├── Services/                   # Business logic
│   ├── Admin/
│   ├── Account/
│   └── StudentServices/
├── wwwroot/                    # Static files
│   ├── css/
│   │   ├── admin.css
│   │   └── Dashboard.css
│   └── js/
└── Data/
    └── ApplicationDbContext.cs # EF Core context
```

## 🔐 User Roles

### Admin
- Full system access
- Create courses, semesters, and subjects
- Manage all users and students
- Assign subjects to teachers
- Manage events and calendar
- Semester upgrades and batch operations

### Staff/Teachers
- View assigned subjects and students
- Manage class materials
- Limited to assigned courses

### Students
- View enrolled courses and subjects
- Access course materials
- Calendar visibility

## 🎯 Suggested Enhancements

To further improve the admin experience, consider implementing:

1. **Dashboard Analytics** - Display key metrics and statistics
2. **Bulk Operations** - Import/export students via CSV/Excel
3. **Activity Logging** - Track admin actions and changes
4. **Advanced Search** - Multi-filter search for students and courses
5. **Data Export** - Generate PDF reports and Excel sheets
6. **Notifications System** - Real-time alerts and announcements
7. **Audit Trail** - Monitor critical operations
8. **Bulk Email** - Send notifications to students/staff

## 🔧 Configuration

### Email Service
Configure email settings in `appsettings.json` for sending notifications:
```json
{
  "EmailSettings": {
    "SmtpServer": "your-smtp-server",
    "SmtpPort": 587,
    "SenderEmail": "your-email@example.com"
  }
}
```

### Database
Update connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=AuthenticationDB;Trusted_Connection=true;"
  }
}
```

## 📝 API Endpoints

### Admin Routes
- `GET /Admin/Index` - Dashboard
- `POST /Admin/CreateCourseAndSemester` - Create courses
- `POST /Admin/AssignSubject` - Assign subjects to teachers
- `POST /Admin/UpgradeSemester` - Upgrade student semesters
- `POST /Admin/StudentBySemester` - Get students by semester
- `POST /api/events` - Create calendar events
- `DELETE /api/events/{id}` - Delete calendar events

### Data Routes
- `GET /Admin/StudentData` - View all students
- `POST /Teacher/GetSemesterByCourse` - Get semesters for a course
- `POST /Admin/EditStudentData` - Edit student information

## 🐛 Known Issues & Future Improvements

- Notification system currently shows empty bell icon (feature ready)
- Export/reporting features need implementation
- Mobile responsiveness can be enhanced
- Add two-factor authentication option

## 👨‍💻 Contributing

1. Create a new branch for your feature
2. Commit your changes with clear messages
3. Push to your branch
4. Submit a pull request

## 📄 License

This project is currently unlicensed. Please contact the repository owner for licensing information.

## 📧 Support & Contact

For questions or issues, please open a GitHub issue in the repository.

---

**Last Updated**: June 2026
**Version**: 1.0.0
