using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Formularios.Models;

namespace Formularios.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Resultado(string nombreCompleto, int edad, int dni,bool trabaja, string tipoEmpleo,  double ingresoMensual, bool tieneDeudas,  bool deudaTarjetaCredito, bool deudaPrestamoBancario, bool deudaPrestamoInformal,  double montoSolicitado, int plazoDevolucion, bool aceptaTerminos)
    {
        Solicitante solicitante = new Solicitante(nombreCompleto, edad, dni, trabaja, tipoEmpleo, ingresoMensual, tieneDeudas, deudaTarjetaCredito, deudaPrestamoBancario, deudaPrestamoInformal, montoSolicitado, plazoDevolucion);
        bool esApto = true;
        if (solicitante.MostrarEdad() < 18) esApto = false;
        if (solicitante.MostrarTrabaja() == false) esApto = false;
        if (solicitante.MostrarIngresoMensual() < 250000) esApto = false;
        if (solicitante.MostrarMontoSolicitado() > solicitante.MostrarIngresoMensual() * 5) esApto = false;
        if (solicitante.MostrarTieneDeudas() == true) esApto = false;
        if (aceptaTerminos == false) esApto = false;

        ViewBag.Nombre = solicitante.MostrarNombreCompleto();
        ViewBag.Resultado = esApto ? "APTO PARA PRÉSTAMO" : "NO APTO PARA PRÉSTAMO";

        return View();
    }
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}