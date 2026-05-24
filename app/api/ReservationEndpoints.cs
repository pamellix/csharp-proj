using EquipmentRental.dto;
using EquipmentRental.dto.request;
using EquipmentRental.dto.response;
using EquipmentRental.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentRental.api;

public static class ReservationEndpoints
{
    public static RouteGroupBuilder MapReservationEndpoints(this RouteGroupBuilder group)
    {
        var reservationGroup = group.MapGroup("/reservations")
            .WithTags("Reservations");

        reservationGroup.MapGet("/", async (
                IReservationService service, IMapper mapper) =>
            {
                var reservations = await service.GetAllAsync();
                return Results.Ok(reservations.Select(mapper.Map));
            })
            .WithSummary("Получить список всех резервов")
            .Produces<IEnumerable<ReservationResponse>>();

        reservationGroup.MapGet("/{id:guid}", async (
                Guid id,
                IReservationService service,
                IMapper mapper) =>
            {
                var reservation = await service.GetByIdAsync(id);
                return reservation is null
                    ? Results.NotFound(new ErrorResponse { Message = "Резерв не найден" })
                    : Results.Ok(mapper.Map(reservation));
            })
            .WithSummary("Получить резерв по ID")
            .Produces<ReservationResponse>()
            .Produces<ErrorResponse>(404);
        
        reservationGroup.MapPost("/", async (
            [FromBody] CreateReservationRequest request, 
            IReservationService service,
            IMapper mapper) =>
        {
            try
            {
                var reservation = await service.CreateAsync(request);
                var response = mapper.Map(reservation);
                return Results.Created($"/api/reservations/{reservation.Id}", response);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new ErrorResponse { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new ErrorResponse { Message = ex.Message });
            }
        })
        .WithSummary("Создать резерв (когда всё оборудование занято)")
        .Produces<ReservationResponse>(201)
        .Produces<ErrorResponse>(400);
        
        reservationGroup.MapPost("/{id:guid}/activate", async (
            Guid id, 
            IReservationService service,
            IMapper mapper) =>
        {
            try
            {
                var rental = await service.ActivateAsync(id);
                return rental is null
                    ? Results.NotFound(new ErrorResponse { Message = "Резерв не найден" })
                    : Results.Ok(new
                    {
                        message = "Резерв активирован! Аренда создана автоматически",
                        rental = mapper.Map(rental)
                    });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new ErrorResponse { Message = ex.Message });
            }
        })
        .WithSummary("Активировать резерв => автоматически создаёт аренду")
        .Produces<RentalResponse>()
        .Produces<ErrorResponse>(400)
        .Produces<ErrorResponse>(404);
        
        reservationGroup.MapDelete("/{id:guid}", async (Guid id, IReservationService service) =>
            {
                try
                {
                    var cancelled = await service.CancelAsync(id);
                    return cancelled
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Резерв не найден" });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Отменить резерв")
            .Produces(204)
            .Produces<ErrorResponse>(400)
            .Produces<ErrorResponse>(404);

        return group;
    }
}