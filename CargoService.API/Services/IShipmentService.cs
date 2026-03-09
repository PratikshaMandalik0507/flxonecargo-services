using CargoService.API.Models;

namespace CargoService.API.Services
{
    public interface IShipmentService
    {
        List<CargoShipment> GetAll();

        CargoShipment Get(Guid id);

        CargoShipment Create(CargoShipment shipment);

        void Delete(Guid id);
    }
}