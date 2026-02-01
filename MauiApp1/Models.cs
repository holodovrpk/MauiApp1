using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp1
{
    public class Engineer
    {
        public int id { get; set; }
        public string fullName { get; set; } = "";
        public string phone { get; set; } = "";
        public string login { get; set; } = "";
        public string password { get; set; } = "";
    }

    public class Note
    {
        public string title { get; set; } = "";
        public string text { get; set; } = "";
        public string photo { get; set; } = "";
    }

    public class Maintenance
    {
        public int requestId { get; set; }
        public string serviceType { get; set; } = "";   // "Плановое" / "Аварийное"
        public string dueDate { get; set; } = "";       // "YYYY-MM-DD"
        public string priority { get; set; } = "";      // "Обычный" / "Срочный"
        public int assignedEngineerId { get; set; }     // 0 если не назначен
        public string status { get; set; } = "";        // "Принята" / ...
        public Note note { get; set; } = new();
    }

    public class Stock
    {
        public int productId { get; set; }
        public string productName { get; set; } = "";
        public double quantity { get; set; }
        public string unit { get; set; } = "";
        public double minAllowed { get; set; }
    }

    public class Machine
    {
        public int machineId { get; set; }
        public string address { get; set; } = "";
        public string serialNumber { get; set; } = "";
        public string model { get; set; } = "";
        public string workStatus { get; set; } = "";

        public List<Stock> stocks { get; set; } = new();
        public Maintenance maintenance { get; set; } = new();
    }

    
}
