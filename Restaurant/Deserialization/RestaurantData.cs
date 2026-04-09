using System.Text.Json;
using System.Xml.Serialization;


namespace Restaurant.Deserialization
{
    public class RestaurantData
    {
        public string? Name { get; set; }
        public Tables? Tables { get; set; }
        public Menu? Menu { get; set; }
        public Waiters? Waiters { get; set; }
        public RestaurantData() { }
        public RestaurantData(string filePath)
        {
            string extension = filePath.Substring(filePath.LastIndexOf('.'));
            RestaurantData? data = null ;
            if (extension == ".json")
            {
                string jsonString = File.ReadAllText(filePath);
                data = JsonSerializer.Deserialize<RestaurantData>(jsonString)
                       ?? throw new Exception("Не удалось десериализовать JSON");

            }
            else if (extension == ".xml")
            {
                string xmlString = File.ReadAllText(filePath);
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(RestaurantData));
                data = (RestaurantData?)xmlSerializer.Deserialize(new StringReader(xmlString))
                       ?? throw new Exception("Не удалось десериализовать XML");
            }

            else
            {
                throw new Exception($"Неподдерживаемый формат файла: {extension}");
            }
            Name = data.Name;
            Tables = data.Tables;
            Menu = data.Menu;
            Waiters = data.Waiters;
        }
    }
}
