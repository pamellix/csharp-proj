using EquipmentRental.dto;
using EquipmentRental.dto.request;
using EquipmentRental.dto.response;
using EquipmentRental.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentRental.api;

public static class RentalEndpoints
{
    public static RouteGroupBuilder MapRentalsEndpoints(this RouteGroupBuilder group)
    {
        var rentalGroup = group.MapGroup("/rentals")
            .WithTags("Rentals");

        rentalGroup.MapGet("/", async (IRentalService service, IMapper mapper) =>
            {
                var rentals = await service.GetAllAsync();
                return Results.Ok(rentals.Select(mapper.Map));
            })
            .WithSummary("Получить список всех аренд")
            .Produces<IEnumerable<RentalResponse>>();

        rentalGroup.MapGet("/{id:guid}", async (Guid id, IRentalService service, IMapper mapper) =>
            {
                var rental = await service.GetByIdAsync(id);
                return rental is null
                    ? Results.NotFound(new ErrorResponse
                    {
                        Message = "Аренда не найдена"
                    })
                    : Results.Ok(mapper.Map(rental));
            })
            .WithSummary("Получить аренду по ID")
            .Produces<RentalResponse>()
            .Produces<ErrorResponse>(404);

        rentalGroup.MapPost("/", async (
                [FromBody] CreateRentalRequest request,
                IRentalService service,
                IMapper mapper) =>
            {
                try
                {
                    var rental = await service.CreateAsync(request);
                    var response = mapper.Map(rental);
                    return
                        Results.Created($"/api/rentals/{rental.Id}", response);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse
                    {
                        Message = ex.Message
                    });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse
                    {
                        Message = ex.Message
                    });
                }
            })
            .WithSummary("Создать аренду оборудования")
            .Produces<RentalResponse>(201)
            .Produces<ErrorResponse>(400);

        rentalGroup.MapPost("/{id:guid}/return", async (
                Guid id,
                IRentalService service,
                IMapper mapper) =>
            {
                try
                {
                    var rental = await service.ReturnAsync(id);
                    return rental is null
                        ? Results.NotFound(new ErrorResponse
                        {
                            Message = "Аренда не найдена"
                        })
                        : Results.Ok(new
                        {
                            message = rental.OverdueFine > 0
                                ? $"Оборудование возвращено. Начислен штраф: {rental.OverdueFine:F2} рублей"
                                : "Оборудование возвращено вовремя",
                            rental = mapper.Map(rental)
                        });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse
                    {
                        Message = ex.Message
                    });
                }
            })
            .WithSummary("Вернуть оборудование (рассчитать штраф за просрочку)")
            .Produces<RentalResponse>()
            .Produces<ErrorResponse>(400)
            .Produces<ErrorResponse>(404);

        return group;
    }
}