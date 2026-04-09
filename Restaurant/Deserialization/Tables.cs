namespace Restaurant.Deserialization
{
    public class Tables
    {
        public int TotalTables { get; set; }
        public int FreeTables { get; set; }
        public int OccupiedTables { get; set; }
        public bool IsReservationAvailable { get; set; }
        public List<Table>? FreeTablesList { get; set; }
    }
}
