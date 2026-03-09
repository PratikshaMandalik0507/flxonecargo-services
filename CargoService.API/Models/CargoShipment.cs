namespace CargoService.API.Models
{
    public class CargoShipment
    {
        public Guid Id { get; set; }

        public string Origin { get; set; }

        public string Destination { get; set; }

        public double Weight { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}