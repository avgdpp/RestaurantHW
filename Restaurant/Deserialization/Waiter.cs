namespace Restaurant.Deserialization
{
    public class Waiter
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public Schedule? Schedule { get; set; }
    }
}
