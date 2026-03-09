using CargoService.API.Models;

namespace CargoService.API.Services
{
    public class ShipmentService : IShipmentService
    {
        private static List<CargoShipment> shipments = new();

        public List<CargoShipment> GetAll()
        {
            return shipments;
        }

        public CargoShipment Get(Guid id)
        {
            return shipments.FirstOrDefault(x => x.Id == id);
        }

        public CargoShipment Create(CargoShipment shipment)
        {
            shipment.Id = Guid.NewGuid();
            shipment.CreatedDate = DateTime.UtcNow;

            shipments.Add(shipment);

            return shipment;
        }

        public void Delete(Guid id)
        {
            var shipment = shipments.FirstOrDefault(x => x.Id == id);

            if (shipment != null)
                shipments.Remove(shipment);
        }
    }
}