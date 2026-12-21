using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity.UI.Services;
using NorthwindWeb.Models;

namespace NorthwindWeb.Services;

/// <summary>
/// Construye y envía la alerta de existencias bajas.
/// La estructura visual está en Templates/AlertaStock.html;
/// esta clase solo arma los datos y delega el envío a IEmailSender (SMTP).
/// </summary>
public sealed class StockNotificationService
{
    private readonly IEmailSender _emailSender;
    private readonly IConfiguration _config;
    private readonly IWebHostEnvironment _env;

    public StockNotificationService(
        IEmailSender emailSender, IConfiguration config, IWebHostEnvironment env)
    {
        _emailSender = emailSender;
        _config = config;
        _env = env;
    }

    /// <summary>Límite mínimo de existencias (configurable, por defecto 10).</summary>
    public int LimiteStock =>
        int.TryParse(_config["Notificaciones:LimiteStock"], out var limite) ? limite : 10;

    /// <summary>Indica si las unidades están por debajo del límite.</summary>
    public bool EstaBajoLimite(short? unidades) =>
        unidades.HasValue && unidades.Value < LimiteStock;

    public async Task NotificarStockBajoAsync(
        Product product, string? categoria, string operacion, string? usuario)
    {
        // El modelo Northwind no tiene correo del encargado de inventario,
        // por eso se usa una dirección de pruebas configurada en User Secrets.
        var destinatario = _config["Notificaciones:Destinatario"]
            ?? throw new InvalidOperationException(
                "Falta la configuración Notificaciones:Destinatario.");

        var rutaPlantilla = Path.Combine(_env.ContentRootPath, "Templates", "AlertaStock.html");
        var plantilla = await File.ReadAllTextAsync(rutaPlantilla);

        var titulo = $"Existencias bajas: {product.ProductName}";
        var datos = new Dictionary<string, string?>
        {
            ["Titulo"] = titulo,
            ["ProductoId"] = product.ProductId.ToString(),
            ["Producto"] = product.ProductName,
            ["Categoria"] = categoria ?? "Sin categoría",
            ["Unidades"] = (product.UnitsInStock ?? 0).ToString(),
            ["Limite"] = LimiteStock.ToString(),
            ["UnidadesPedidas"] = (product.UnitsOnOrder ?? 0).ToString(),
            ["Operacion"] = operacion,
            ["Usuario"] = usuario ?? "Sistema",
            ["FechaGeneracion"] = DateTime.Now.ToString(
                "dd/MM/yyyy HH:mm:ss", CultureInfo.GetCultureInfo("es-EC"))
        };

        var html = ConstruirHtml(plantilla, datos);
        await _emailSender.SendEmailAsync(destinatario, $"[Northwind] {titulo}", html);
    }

    /// <summary>
    /// Reemplaza los marcadores {{Clave}} por los datos.
    /// HtmlEncode evita que un texto ingresado por el usuario (por ejemplo
    /// un nombre de producto con etiquetas) se interprete como HTML.
    /// </summary>
    public static string ConstruirHtml(string plantilla, IDictionary<string, string?> datos) =>
        Regex.Replace(plantilla, @"\{\{(\w+)\}\}", m =>
            datos.TryGetValue(m.Groups[1].Value, out var valor)
                ? WebUtility.HtmlEncode(valor ?? "No registrado")
                : m.Value);
}
