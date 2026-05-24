using EquipmentRental.dto.response;
using EquipmentRental.model;

namespace EquipmentRental.dto;

public interface IMapper
{
    EquipmentResponse Map(Equipment equipment);
    CustomerResponse Map(Customer customer);
    RentalResponse Map(Rental rental);
    ReservationResponse Map(Reservation reservation);
}