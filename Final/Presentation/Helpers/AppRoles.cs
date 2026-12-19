namespace Presentation.Helpers
{
    public static class AppRoles
    {
        public const string Admin = "Admin";
        public const string Manager = "Manager";
        public const string Storekeeper = "Storekeeper";
        public const string Viewer = "Viewer";

        public static readonly string[] All = { Admin, Manager, Storekeeper, Viewer };
    }

    public static class Policies
    {
        public const string ManageMasterData = "ManageMasterData"; // Admin
        public const string RecordMovements = "RecordMovements";  // Admin, Manager, Storekeeper
        public const string ApproveOps = "ApproveOps";       // Admin, Manager
        public const string ManageWarehouse = "ManageWarehouse";  // Admin, Manager
    }
}