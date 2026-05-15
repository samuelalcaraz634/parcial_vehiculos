using sa_vehiculos_lib.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using sa_vehiculos_lib.implementaciones;
using sa_vehiculos_lib.interfaces;

namespace sa_vehiculos_aspnpresentacion.Pages
{
    public class VentasModel : PageModel
    {
        private IVentasNegocio iVentasNegocio;

        [BindProperty] public bool Borrando { get; set; }
        [BindProperty] public List<Ventas>? Lista { get; set; }
        [BindProperty] public Ventas? Ventas { get; set; }

        // ✅ FIX Bug 1: los detalles se capturan desde el formulario
        [BindProperty] public List<Detalles> DetallesForm { get; set; } = new();

        public VentasModel()
        {
            iVentasNegocio = new VentasNegocio();
        }

        public void OnGet()
        {
            OnPostBtRefrescar();
        }

        public void OnPostBtCerrar()
        {
            OnPostBtRefrescar();
        }

        public void OnPostBtRefrescar()
        {
            try
            {
                if (iVentasNegocio == null) return;
                Lista = iVentasNegocio.Consultar();
                Ventas = null;
                DetallesForm = new();
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtNuevo()
        {
            Ventas = new Ventas();
            DetallesForm = new List<Detalles>
            {
                // ✅ Se agrega un detalle vacío para que el usuario lo llene
                new Detalles()
            };
        }

        public void OnPostBtModificar(string data)
        {
            try
            {
                OnPostBtRefrescar();
                Ventas = Lista!.FirstOrDefault(x => x.Id == Convert.ToInt32(data));
                DetallesForm = Ventas?.Detalles ?? new List<Detalles> { new Detalles() };
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Ventas == null) return;

                // ✅ FIX Bug 1: asignar los detalles del formulario a la entidad
                Ventas.Detalles = DetallesForm
                    .Where(d => !string.IsNullOrEmpty(d.Producto) && d.Precio > 0)
                    .ToList();

                if (Ventas.Detalles.Count == 0)
                {
                    ViewData["Mensaje"] = "Debe ingresar al menos un producto con precio.";
                    return;
                }

                if (Ventas.Id == 0)
                    Ventas = iVentasNegocio.Guardar(Ventas);
                else
                    Ventas = iVentasNegocio.Editar(Ventas);

                if (Ventas.Id == 0) return;

                OnPostBtRefrescar();
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Ventas == null || Ventas.Id == 0) return;

                // ✅ FIX: ahora sí llama a Eliminar
                iVentasNegocio.Eliminar(Ventas.Id);
                OnPostBtRefrescar();
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtBorrarVal(string data)
        {
            try
            {
                OnPostBtRefrescar();
                Ventas = Lista!.FirstOrDefault(x => x.Id == Convert.ToInt32(data));
                Borrando = true;
                Lista = null;
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }
    }
}
