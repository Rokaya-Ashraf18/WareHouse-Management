using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.Constants
{
    public class Roles
    {
        public const string Admin = "Admin";

        public const string WarehouseManager =
            "WarehouseManager";

        public const string Storekeeper = "Storekeeper";

        public const string Viewer = "Viewer";

        public static readonly string[] All = [Admin, WarehouseManager, Storekeeper, Viewer];
    }
}
