using EquipmentRental.dto;
using EquipmentRental.dto.request;
using EquipmentRental.dto.response;
using EquipmentRental.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentRental.api;

public static class CustomersEndpoints
{
    public static RouteGroupBuilder MapCustomerEndpoints(this RouteGroupBuilder group)
    {
        var customersGroup = group.MapGroup("/customers").WithTags("Customers");

        customersGroup.MapGet("/", async (ICustomerService service, IMapper mapper) =>
            {
                var customers = await service.GetAllAsync();
                return Results.Ok(customers.Select(mapper.Map));
            })
            .WithSummary("Получить список клиентов")
            .Produces<IEnumerable<CustomerResponse>>();

        customersGroup.MapGet("/{id:guid}", async (Guid id, ICustomerService service, IMapper mapper) =>
            {
                var customer = await service.GetByIdAsync(id);
                return customer is null
                    ? Results.NotFound(new ErrorResponse
                    {
                        Message = "Клиент не найден"
                    })
                    : Results.Ok(mapper.Map(customer));
            })
            .WithSummary("Получить клиента по ID")
            .Produces<CustomerResponse>()
            .Produces<ErrorResponse>(404);

        customersGroup.MapGet("/{id:guid}/active-rentals", async (Guid id, ICustomerService service) =>
            {
                var info = await service.GetActiveRentalsAsync(id);
                return info is null
                    ? Results.NotFound(new ErrorResponse
                    {
                        Message = "Клиент не найден"
                    })
                    : Results.Ok(info);
            })
            .WithSummary("Получить информацию об активных арендах клиента")
            .Produces<CustomerActiveRentalsResponse>()
            .Produces<ErrorResponse>(404);

        customersGroup.MapPost("/", async (
                [FromBody] CreateCustomerRequest request,
                ICustomerService service,
                IMapper mapper) =>
            {
                try
                {
                    var customer = await service.CreateAsync(request);
                    var response = mapper.Map(customer);
                    return Results.Created($"/api/customers/{customer.Id}", response);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse
                    {
                        Message = ex.Message
                    });
                }
            })
            .WithSummary("Создать клиента")
            .Produces<CustomerResponse>()
            .Produces<ErrorResponse>(400);

        customersGroup.MapPut("/{id:guid}", async (
                Guid id,
                [FromBody] UpdateCustomerRequest request,
                ICustomerService service,
                IMapper mapper) =>
            {
                try
                {
                    var customer = await service.UpdateAsync(id, request);
                    return customer is null
                        ? Results.NotFound(new ErrorResponse { Message = "Клиент не найден" })
                        : Results.Ok(mapper.Map(customer));
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Обновить клиента")
            .Produces<CustomerResponse>()
            .Produces<ErrorResponse>(400)
            .Produces<ErrorResponse>(404);

        customersGroup.MapPost("/{id:guid}/pay-fines", async (
                Guid id,
                [FromBody] PayFineRequest request,
                ICustomerService service,
                IMapper mapper) =>
            {
                try
                {
                    var customer = await service.PayFineAsync(id, request);
                    return customer is null
                        ? Results.NotFound(new ErrorResponse
                        {
                            Message = "Клиент не найден"
                        })
                        : Results.Ok(new
                        {
                            message = $"Штраф оплачен: {request.Amount:F2} рублей",
                            customer = mapper.Map(customer)
                        });
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse
                    {
                        Message = ex.Message
                    });
                }
            })
            .WithSummary("Оплатить штраф")
            .Produces<CustomerResponse>()
            .Produces<ErrorResponse>(400)
            .Produces<ErrorResponse>(404);

        customersGroup.MapDelete("/{id:guid}", async (Guid id, ICustomerService service) =>
            {
                try
                {
                    var deleted = await service.DeleteAsync(id);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse
                        {
                            Message = "Клиент не найден"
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
            .WithSummary("Удалить клиента")
            .Produces(204)
            .Produces<ErrorResponse>(400)
            .Produces<ErrorResponse>(404);

        return group;
    }
}