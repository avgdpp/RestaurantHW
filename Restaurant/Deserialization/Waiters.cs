namespace Restaurant.Deserialization
{
    public class Waiters
    {
        public int TotalWaiters { get; set; }
        public string? ShiftToday { get; set; }
        public List<string>? AvailableShifts { get; set; }
        public List<Waiter>? WaitersList { get; set; }
        public Waiter? SeniorWaiter { get; set; }
    }
}
