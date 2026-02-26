using System;
using System.Linq;
using System.Web.Mvc;
using ControlGastos.Models;
using ControlGastos.DAL;
using System.Collections.Generic;

namespace ControlGastos.Controllers
{
    public class HomeController : Controller
    {
        private readonly ControlGastosDAL dal;

        public HomeController()
        {
            dal = new ControlGastosDAL();
        }

        public ActionResult Index()
        {
            try
            {
                DateTime fechaInicio = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DateTime fechaFin = fechaInicio.AddMonths(1).AddDays(-1);

                var dashboard = dal.ObtenerResumenGastos(fechaInicio, fechaFin);
                ViewBag.Categorias = dal.ObtenerCategorias();

                return View(dashboard);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al cargar el dashboard: " + ex.Message;
                ViewBag.Categorias = new List<Categoria>();
                return View(new DashboardViewModel());
            }
        }

        [HttpPost]
        public JsonResult ObtenerDashboard(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                var dashboard = dal.ObtenerResumenGastos(fechaInicio, fechaFin);
                return Json(new ResultadoOperacion
                {
                    Exito = true,
                    Datos = dashboard
                });
            }
            catch (Exception ex)
            {
                return Json(new ResultadoOperacion
                {
                    Exito = false,
                    Mensaje = "Error al obtener datos: " + ex.Message
                });
            }
        }

        public ActionResult Transacciones()
        {
            try
            {
                ViewBag.Categorias = dal.ObtenerCategorias();
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al cargar transacciones: " + ex.Message;
                ViewBag.Categorias = new List<Categoria>();
                return View();
            }
        }

        [HttpPost]
        public JsonResult ObtenerTransacciones(FiltroTransacciones filtro)
        {
            try
            {
                var transacciones = dal.ObtenerTransacciones(filtro);
                return Json(new ResultadoOperacion
                {
                    Exito = true,
                    Datos = transacciones
                });
            }
            catch (Exception ex)
            {
                return Json(new ResultadoOperacion
                {
                    Exito = false,
                    Mensaje = "Error al obtener transacciones: " + ex.Message
                });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult CrearTransaccion(Transaccion transaccion)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int id = dal.InsertarTransaccion(transaccion);
                    
                    return Json(new ResultadoOperacion
                    {
                        Exito = true,
                        Mensaje = "Transacción registrada exitosamente",
                        Datos = new { TransaccionID = id }
                    });
                }
                else
                {
                    var errores = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return Json(new ResultadoOperacion
                    {
                        Exito = false,
                        Mensaje = string.Join(", ", errores)
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new ResultadoOperacion
                {
                    Exito = false,
                    Mensaje = "Error al crear transacción: " + ex.Message
                });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult ActualizarTransaccion(Transaccion transaccion)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    bool actualizado = dal.ActualizarTransaccion(transaccion);

                    return Json(new ResultadoOperacion
                    {
                        Exito = actualizado,
                        Mensaje = actualizado ? "Transacción actualizada exitosamente" : "No se pudo actualizar la transacción"
                    });
                }
                else
                {
                    var errores = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return Json(new ResultadoOperacion
                    {
                        Exito = false,
                        Mensaje = string.Join(", ", errores)
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new ResultadoOperacion
                {
                    Exito = false,
                    Mensaje = "Error al actualizar transacción: " + ex.Message
                });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult EliminarTransaccion(int id)
        {
            try
            {
                bool eliminado = dal.EliminarTransaccion(id);

                return Json(new ResultadoOperacion
                {
                    Exito = eliminado,
                    Mensaje = eliminado ? "Transacción eliminada exitosamente" : "No se pudo eliminar la transacción"
                });
            }
            catch (Exception ex)
            {
                return Json(new ResultadoOperacion
                {
                    Exito = false,
                    Mensaje = "Error al eliminar transacción: " + ex.Message
                });
            }
        }

        [HttpGet]
        public JsonResult ObtenerCategorias()
        {
            try
            {
                var categorias = dal.ObtenerCategorias();
                return Json(new ResultadoOperacion
                {
                    Exito = true,
                    Datos = categorias
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new ResultadoOperacion
                {
                    Exito = false,
                    Mensaje = "Error al obtener categorías: " + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
