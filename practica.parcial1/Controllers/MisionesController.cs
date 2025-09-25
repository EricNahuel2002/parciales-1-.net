using Microsoft.AspNetCore.Mvc;
using practica.parcial1.Models;
using Servicio;
using Entidad;

namespace practica.parcial1.Controllers;

public class MisionesController : Controller
{
    private IMisionesServicio _misionesServicio;

    public MisionesController(IMisionesServicio misionesServicio)
    {
        this._misionesServicio = misionesServicio;
    }
    public IActionResult RegistrarMisionView()
    {
        return View();
    }

    public IActionResult ResultadosView()
    {
        return View(MisionesServicio.ObtenerMisionesOrdenadas());
    }




    [HttpPost]
    public IActionResult Registrar(MisionViewModel misionVM)
    {
        if(!ModelState.IsValid)
        {
            return View("RegistrarMisionView",misionVM);
        }

        Mision mision = this._misionesServicio.RegistrarMision(new Mision(misionVM.NombreSuperheroe, misionVM.CantidadVillanosDerrotados, misionVM.HorasMision));
        TempData["MisionMasReciente"] = $"Ultima mision registrada, heroe: {mision.NombreSuperheroe}, indice de eficiencia: {mision.IndiceEficiencia}";

        return View("RegistrarMisionView");
    }
}
