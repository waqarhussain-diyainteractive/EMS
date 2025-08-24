namespace EducationalManagementSystem.Shared.Constants
{
    public static class Permissions
    {
        public static class Dashboard
        {
            public const string View = "Dashboard.View";
        }

        public static class Users
        {
            public const string View = "Users.View";
            public const string Create = "Users.Create";
            public const string Edit = "Users.Edit";
            public const string Delete = "Users.Delete";
        }

        public static class Roles
        {
            public const string View = "Roles.View";
            public const string Create = "Roles.Create";
            public const string Edit = "Roles.Edit";
            public const string Delete = "Roles.Delete";
        }

        public static class PermissionsManagement
        {
            public const string Manage = "Permissions.Manage";
        }

        public static class Faculty
        {
            public const string View = "Faculty.View";
            public const string Create = "Faculty.Create";
            public const string Edit = "Faculty.Edit";
            public const string Delete = "Faculty.Delete";
            public const string ManageAssignments = "Faculty.ManageAssignments";
        }

        public static class Students
        {
            public const string View = "Students.View";
            public const string Create = "Students.Create";
            public const string Edit = "Students.Edit";
            public const string Delete = "Students.Delete";
            public const string BulkUpload = "Students.BulkUpload";
            public const string ManageEnrollments = "Students.ManageEnrollments";
        }

        public static class Boards
        {
            public const string View = "Boards.View";
            public const string Create = "Boards.Create";
            public const string Edit = "Boards.Edit";
            public const string Delete = "Boards.Delete";
            public const string AssignTradeToBoard = "Boards.AssignTradeToBoard";
            public const string BoardTradeList = "Boards.BoardTradeList";
        }

        public static class Trades
        {
            public const string View = "Trades.View";
            public const string Create = "Trades.Create";
            public const string Edit = "Trades.Edit";
            public const string Delete = "Trades.Delete";
        }

        public static class Batches
        {
            public const string View = "Batches.View";
            public const string Create = "Batches.Create";
            public const string Edit = "Batches.Edit";
            public const string Delete = "Batches.Delete";
        }

        public static class Inventory
        {
            public const string View = "Inventory.View";
            public const string Create = "Inventory.Create";
            public const string Edit = "Inventory.Edit";
            public const string Delete = "Inventory.Delete";
            public const string AddStock = "Inventory.AddStock";
            public const string RecordUsage = "Inventory.RecordUsage";
        }

        public static class Reports
        {
            public const string ViewUsage = "Reports.ViewUsage";
            public const string ViewAttendance = "Reports.ViewAttendance";
        }

        public static class Fees
        {
            public const string View = "Fees.View";
            public const string RecordPayment = "Fees.RecordPayment";
            public const string Edit = "Fees.Edit";
            public const string Delete = "Fees.Delete";
        }

        public static class Feedback
        {
            public const string View = "Feedback.View";
        }

        public static class Attendance
        {
            public const string Mark = "Attendance.Mark";
        }
    }
}