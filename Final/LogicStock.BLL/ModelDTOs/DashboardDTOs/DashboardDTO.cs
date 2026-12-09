        public class DashboardDTO
        {
            public int ActiveWarehouses { get; set; }

            public int ActiveSKUs { get; set; }

            public int LowStockItems { get; set; }

            public int PendingTransfers { get; set; }

            public List<RecentMovementDTO> RecentMovements { get; set; }
                = new List<RecentMovementDTO>();

            public List<LowStockItemDTO> NeedsReorder { get; set; }
                = new List<LowStockItemDTO>();
        }