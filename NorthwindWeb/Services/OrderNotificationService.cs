using System.Globalization;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using NorthwindWeb.Data;

namespace NorthwindWeb.Services;

public interface IOrderNotificationService
{
    Task<bool> SendOrderCreatedAsync(short orderId);
}

public sealed class OrderNotificationService : IOrderNotificationService
{
    private readonly NorthwindContext _context;
    private readonly IEmailSender _emailSender;
    private readonly IEmailTemplateRenderer _renderer;
    private readonly IConfiguration _config;
    private readonly ILogger<OrderNotificationService> _logger;

    public OrderNotificationService(
        NorthwindContext context,
        IEmailSender emailSender,
        IEmailTemplateRenderer renderer,
        IConfiguration config,
        ILogger<OrderNotificationService> logger)
    {
        _context = context;
        _emailSender = emailSender;
        _renderer = renderer;
        _config = config;
        _logger = logger;
    }

    public async Task<bool> SendOrderCreatedAsync(short orderId)
    {
        try
        {
            var recipient = _config["Notifications:Recipient"];
            if (string.IsNullOrWhiteSpace(recipient))
            {
                _logger.LogWarning(
                    "Notifications:Recipient no configurado. Pedido {OrderId} sin notificación.",
                    orderId);
                return false;
            }

            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.ShipViaNavigation)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order is null)
            {
                return false;
            }

            var destino = string.Join(", ", new[]
            {
                order.ShipAddress, order.ShipCity, order.ShipCountry
            }.Where(s => !string.IsNullOrWhiteSpace(s)));

            var details = new List<KeyValuePair<string, string?>>
            {
                new("Número de pedido", order.OrderId.ToString()),
                new("Fecha del pedido", order.OrderDate?.ToString("dd/MM/yyyy")),
                new("Fecha requerida", order.RequiredDate?.ToString("dd/MM/yyyy")),
                new("Cliente", order.Customer?.CompanyName ?? order.CustomerId),
                new("Empleado", order.Employee is null
                    ? null
                    : $"{order.Employee.FirstName} {order.Employee.LastName}"),
                new("Transportista", order.ShipViaNavigation?.CompanyName),
                new("Flete", order.Freight?.ToString("C2", CultureInfo.GetCultureInfo("en-US"))),
                new("Destino", destino)
            };

            var html = await _renderer.RenderAsync(
                $"Nuevo pedido #{order.OrderId} registrado",
                "Se registró un nuevo pedido en Northwind. A continuación se presenta el resumen de la operación.",
                details);

            await _emailSender.SendEmailAsync(
                recipient,
                $"Northwind | Pedido #{order.OrderId} registrado",
                html);

            _logger.LogInformation(
                "Notificación del pedido {OrderId} enviada.", order.OrderId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "El pedido {OrderId} se registró, pero la notificación no pudo entregarse.",
                orderId);
            return false;
        }
    }
}