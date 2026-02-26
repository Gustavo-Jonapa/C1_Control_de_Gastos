using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using ControlGastos.Models;

namespace ControlGastos.DAL
{
    /// Clase de acceso a datos
    public class ControlGastosDAL
    {
        private readonly string connectionString;

        public ControlGastosDAL()
        {
            connectionString = ConfigurationManager.ConnectionStrings["ControlGastosConnection"].ConnectionString;
        }

        #region Categorías

        /// <summary>
        /// Obtiene todas las categorías activas
        /// </summary>
        public List<Categoria> ObtenerCategorias()
        {
            List<Categoria> categorias = new List<Categoria>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_ObtenerCategorias", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categorias.Add(new Categoria
                            {
                                CategoriaID = Convert.ToInt32(reader["CategoriaID"]),
                                Nombre = reader["Nombre"].ToString(),
                                Icono = reader["Icono"].ToString(),
                                Color = reader["Color"].ToString(),
                                Descripcion = reader["Descripcion"].ToString(),
                                FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                                Activo = Convert.ToBoolean(reader["Activo"])
                            });
                        }
                    }
                }
            }

            return categorias;
        }

        #endregion

        #region Transacciones

        /// <summary>
        /// Inserta una nueva transacción
        /// </summary>
        public int InsertarTransaccion(Transaccion transaccion)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_InsertarTransaccion", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Concepto", transaccion.Concepto);
                    cmd.Parameters.AddWithValue("@Monto", transaccion.Monto);
                    cmd.Parameters.AddWithValue("@CategoriaID", transaccion.CategoriaID);
                    cmd.Parameters.AddWithValue("@FechaTransaccion", transaccion.FechaTransaccion);
                    cmd.Parameters.AddWithValue("@Notas", (object)transaccion.Notas ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TipoTransaccion", transaccion.TipoTransaccion);

                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Obtiene transacciones con filtros opcionales
        /// </summary>
        public List<Transaccion> ObtenerTransacciones(FiltroTransacciones filtro = null)
        {
            List<Transaccion> transacciones = new List<Transaccion>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_ObtenerTransacciones", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FechaInicio", (object)filtro?.FechaInicio ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@FechaFin", (object)filtro?.FechaFin ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CategoriaID", (object)filtro?.CategoriaID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TipoTransaccion", (object)filtro?.TipoTransaccion ?? DBNull.Value);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            transacciones.Add(new Transaccion
                            {
                                TransaccionID = Convert.ToInt32(reader["TransaccionID"]),
                                Concepto = reader["Concepto"].ToString(),
                                Monto = Convert.ToDecimal(reader["Monto"]),
                                FechaTransaccion = Convert.ToDateTime(reader["FechaTransaccion"]),
                                Notas = reader["Notas"] != DBNull.Value ? reader["Notas"].ToString() : "",
                                TipoTransaccion = reader["TipoTransaccion"].ToString(),
                                CategoriaNombre = reader["CategoriaNombre"].ToString(),
                                CategoriaIcono = reader["CategoriaIcono"].ToString(),
                                CategoriaColor = reader["CategoriaColor"].ToString(),
                                CategoriaID = 0 // Se puede obtener si es necesario
                            });
                        }
                    }
                }
            }

            return transacciones;
        }

        /// <summary>
        /// Actualiza una transacción existente
        /// </summary>
        public bool ActualizarTransaccion(Transaccion transaccion)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_ActualizarTransaccion", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@TransaccionID", transaccion.TransaccionID);
                    cmd.Parameters.AddWithValue("@Concepto", transaccion.Concepto);
                    cmd.Parameters.AddWithValue("@Monto", transaccion.Monto);
                    cmd.Parameters.AddWithValue("@CategoriaID", transaccion.CategoriaID);
                    cmd.Parameters.AddWithValue("@FechaTransaccion", transaccion.FechaTransaccion);
                    cmd.Parameters.AddWithValue("@Notas", (object)transaccion.Notas ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TipoTransaccion", transaccion.TipoTransaccion);

                    conn.Open();
                    int filasAfectadas = Convert.ToInt32(cmd.ExecuteScalar());
                    return filasAfectadas > 0;
                }
            }
        }

        /// <summary>
        /// Elimina una transacción
        /// </summary>
        public bool EliminarTransaccion(int transaccionID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_EliminarTransaccion", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TransaccionID", transaccionID);

                    conn.Open();
                    int filasAfectadas = Convert.ToInt32(cmd.ExecuteScalar());
                    return filasAfectadas > 0;
                }
            }
        }

        #endregion

        #region Dashboard y Resúmenes

        /// <summary>
        /// Obtiene el resumen de gastos para el dashboard
        /// </summary>
        public DashboardViewModel ObtenerResumenGastos(DateTime fechaInicio, DateTime fechaFin)
        {
            DashboardViewModel dashboard = new DashboardViewModel
            {
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                GastosPorCategoria = new List<GastoPorCategoria>(),
                UltimasTransacciones = new List<Transaccion>()
            };

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_ObtenerResumenGastos", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                    cmd.Parameters.AddWithValue("@FechaFin", fechaFin);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        // Primera tabla: Totales
                        if (reader.Read())
                        {
                            dashboard.TotalGastos = reader["TotalGastos"] != DBNull.Value ? Convert.ToDecimal(reader["TotalGastos"]) : 0;
                            dashboard.TotalIngresos = reader["TotalIngresos"] != DBNull.Value ? Convert.ToDecimal(reader["TotalIngresos"]) : 0;
                            dashboard.NumeroGastos = reader["NumeroGastos"] != DBNull.Value ? Convert.ToInt32(reader["NumeroGastos"]) : 0;
                            dashboard.NumeroIngresos = reader["NumeroIngresos"] != DBNull.Value ? Convert.ToInt32(reader["NumeroIngresos"]) : 0;
                            dashboard.Balance = dashboard.TotalIngresos - dashboard.TotalGastos;
                        }

                        // Segunda tabla: Gastos por categoría
                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                dashboard.GastosPorCategoria.Add(new GastoPorCategoria
                                {
                                    Categoria = reader["Categoria"].ToString(),
                                    Icono = reader["Icono"].ToString(),
                                    Color = reader["Color"].ToString(),
                                    Total = Convert.ToDecimal(reader["Total"]),
                                    Cantidad = Convert.ToInt32(reader["Cantidad"])
                                });
                            }
                        }
                    }
                }

                // Calcular porcentajes
                if (dashboard.TotalGastos > 0)
                {
                    foreach (var gasto in dashboard.GastosPorCategoria)
                    {
                        gasto.Porcentaje = Math.Round((gasto.Total / dashboard.TotalGastos) * 100, 2);
                    }
                }

                // Obtener últimas transacciones
                var filtro = new FiltroTransacciones
                {
                    FechaInicio = fechaInicio,
                    FechaFin = fechaFin
                };
                var todasTransacciones = ObtenerTransacciones(filtro);
                dashboard.UltimasTransacciones = todasTransacciones.Take(10).ToList();
            }

            return dashboard;
        }

        #endregion
    }
}
