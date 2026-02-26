using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ControlGastos.Models
{
    /// Modelo para la Categoria
    public class Categoria
    {
        public int CategoriaID { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El icono es requerido")]
        [StringLength(50)]
        public string Icono { get; set; }

        [Required(ErrorMessage = "El color es requerido")]
        [StringLength(20)]
        public string Color { get; set; }

        [StringLength(255)]
        public string Descripcion { get; set; }

        public DateTime FechaCreacion { get; set; }

        public bool Activo { get; set; }
    }

    /// Modelo para la Transaccion
    public class Transaccion
    {
        public int TransaccionID { get; set; }

        [Required(ErrorMessage = "El concepto es requerido")]
        [StringLength(255)]
        public string Concepto { get; set; }

        [Required(ErrorMessage = "El monto es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
        [DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
        public decimal Monto { get; set; }

        [Required(ErrorMessage = "La categoría es requerida")]
        public int CategoriaID { get; set; }

        [Required(ErrorMessage = "La fecha es requerida")]
        [DataType(DataType.DateTime)]
        public DateTime FechaTransaccion { get; set; }

        public string Notas { get; set; }

        [Required(ErrorMessage = "El tipo de transacción es requerido")]
        [RegularExpression("^(Ingreso|Gasto)$", ErrorMessage = "Tipo inválido")]
        public string TipoTransaccion { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string CategoriaNombre { get; set; }
        public string CategoriaIcono { get; set; }
        public string CategoriaColor { get; set; }
    }

    public class DashboardViewModel
    {
        public decimal TotalGastos { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal Balance { get; set; }
        public int NumeroGastos { get; set; }
        public int NumeroIngresos { get; set; }
        public List<GastoPorCategoria> GastosPorCategoria { get; set; }
        public List<Transaccion> UltimasTransacciones { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }

    public class GastoPorCategoria
    {
        public string Categoria { get; set; }
        public string Icono { get; set; }
        public string Color { get; set; }
        public decimal Total { get; set; }
        public int Cantidad { get; set; }
        public decimal Porcentaje { get; set; }
    }

    public class FiltroTransacciones
    {
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public int? CategoriaID { get; set; }
        public string TipoTransaccion { get; set; }
    }

    /// Respuesta del JSON
    public class ResultadoOperacion
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; }
        public object Datos { get; set; }
    }
}
