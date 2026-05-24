using EquipmentRental.dto;
using EquipmentRental.dto.request;
using EquipmentRental.dto.response;
using EquipmentRental.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentRental.api;

public static class EquipmentEndpoints
{
    public static RouteGroupBuilder MapEquipmentEndpoints(this RouteGroupBuilder group)
    {
        var equipmentGroup = group.MapGroup("/equipment").WithTags("Equipment");

        equipmentGroup.MapGet("/", async (IEquipmentService service, IMapper mapper) =>
        {
            var equipment = await service.GetAllAsync();
            return Results.Ok(equipment.Select(mapper.Map));
        })
            .WithSummary("Получить список оборудования")
            .Produces<IEnumerable<EquipmentResponse>>();

        equipmentGroup.MapGet("/{id:guid}", async (Guid id, IEquipmentService service, IMapper mapper) =>
            {
                var equipment = await service.GetByIdAsync(id);
                return equipment is null
                    ? Results.NotFound(new ErrorResponse { Message = "Оборудование не найдено" })
                    : Results.Ok(mapper.Map(equipment));
            })
            .WithSummary("Получить оборудование по ID")
            .Produces<EquipmentResponse>()
            .Produces<ErrorResponse>(404);

        equipmentGroup.MapPost("/", async (
                [FromBody] CreateEquipmentRequest request,
                IEquipmentService service,
                IMapper mapper) =>
            {
                try
                {
                    var equipment = await service.CreateAsync(request);
                    var response = mapper.Map(equipment);
                    return Results.Created($"/api/equipment/{equipment.Id}", response);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse
                    {
                        Message = ex.Message
                    });
                }
            })
            .WithSummary("Создать оборудование")
            .Produces<EquipmentResponse>(201)
            .Produces<ErrorResponse>(400);

        equipmentGroup.MapPut("/{id:guid}", async (
                Guid id,
                [FromBody] UpdateEquipmentRequest request,
                IEquipmentService service,
                IMapper mapper) =>
            {
                try
                {
                    var equipment = await service.UpdateAsync(id, request);

                    return equipment is null
                        ? Results.NotFound(new ErrorResponse
                        {
                            Message = "Оборудование не найдено"
                        })
                        : Results.Ok(mapper.Map(equipment));
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse
                    {
                        Message = ex.Message
                    });
                }
            })
            .WithSummary("Обновить оборудование")
            .Produces<EquipmentResponse>()
            .Produces<ErrorResponse>(400)
            .Produces<ErrorResponse>(404);

        equipmentGroup.MapDelete("/{id:guid}", async (Guid id, IEquipmentService service) =>
            {
                try
                {
                    var deleted = await service.DeleteAsync(id);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse
                        {
                            Message = "Оборудование не найдено"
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
            .WithSummary("Удалить оборудование")
            .Produces(204)
            .Produces<ErrorResponse>(400)
            .Produces<ErrorResponse>(404);

        return group;
    }
}