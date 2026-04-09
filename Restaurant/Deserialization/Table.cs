namespace Restaurant.Deserialization
{
    public class Table
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public int Capacity { get; set; }
        public bool IsWindowSeat { get; set; }
        public string? Status { get; set; }
        public Location? Location { get; set; }
    }
}
