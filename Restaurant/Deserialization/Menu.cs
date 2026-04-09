namespace Restaurant.Deserialization
{
    public class Menu
    {
        public int TotalDishes { get; set; }
        public string? MenuTypeToday { get; set; }
        public List<string>? AvailableMenuTypes { get; set; }
        public List<Dish>? Dishes { get; set; }
        public List<Dish>? KidsMenu { get; set; }
    }
}
