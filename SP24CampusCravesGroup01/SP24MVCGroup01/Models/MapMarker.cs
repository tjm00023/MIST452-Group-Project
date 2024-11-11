namespace SP24MVCGroup01.Models
{
    public class MapMarker
    {
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        public string Label { get; set; }
        public int ID { get; set; }
        public string Color { get; set; } = "Blue";

        public MapMarker(int id, string label, double lon, double lat, string color = "Blue")
        {
            this.ID = id;
            this.Label = label;
            this.Longitude = lon;
            this.Latitude = lat;
            this.Color = color;
        }
    }
}
