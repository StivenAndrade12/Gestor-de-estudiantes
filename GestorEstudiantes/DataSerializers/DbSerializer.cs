using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data; 

namespace DataSerializers
{
    public static class DbSerializer
    {
        // La cadena de conexión se sigue leyendo del App.config
        private static string connString = ConfigurationManager.ConnectionStrings["GestorEstudiantesConnection"].ConnectionString;

        // Taller Paso 2.1: Cargar Estudiantes (sin actividades)
        public static List<Estudiante> LoadFromDb()
        {
            var estudiantes = new List<Estudiante>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT Id, Nombre, Edad, Nota1, Nota2, Nota3, Genero FROM Estudiantes";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Estudiante est = new Estudiante
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Nombre = reader["Nombre"].ToString(),
                                    Edad = Convert.ToInt32(reader["Edad"]),
                                    Nota1 = Convert.ToDouble(reader["Nota1"]),
                                    Nota2 = Convert.ToDouble(reader["Nota2"]),
                                    Nota3 = Convert.ToDouble(reader["Nota3"]),
                                    Genero = reader["Genero"].ToString()
                                };
                                estudiantes.Add(est);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // CORRECCIÓN: Se quitó "GestorEstudiantes."
                Logger.LogError("LoadFromDb: " + ex.Message); // Taller 4.2
                throw new Exception($"Error al cargar de BD: {ex.Message}");
            }
            return estudiantes;
        }

        // Taller Paso 2.2: Inserción con Transacción (para dos tablas)
        public static void Insert(Estudiante est, List<string> actividades)
        {
            SqlTransaction transaction = null;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();

                    int estudianteId;
                    using (SqlCommand cmd = new SqlCommand(
                        @"INSERT INTO Estudiantes (Nombre, Edad, Nota1, Nota2, Nota3, Genero) 
                          OUTPUT INSERTED.Id
                          VALUES (@Nombre, @Edad, @Nota1, @Nota2, @Nota3, @Genero)", conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", est.Nombre);
                        cmd.Parameters.AddWithValue("@Edad", est.Edad);
                        cmd.Parameters.AddWithValue("@Nota1", est.Nota1);
                        cmd.Parameters.AddWithValue("@Nota2", est.Nota2);
                        cmd.Parameters.AddWithValue("@Nota3", est.Nota3);
                        cmd.Parameters.AddWithValue("@Genero", est.Genero);
                        estudianteId = (int)cmd.ExecuteScalar(); // Obtiene el nuevo ID
                    }

                    // Inserta las actividades en la tabla Actividades
                    foreach (var actividad in actividades)
                    {
                        using (SqlCommand cmdAct = new SqlCommand(
                            @"INSERT INTO Actividades (EstudianteId, Actividad) 
                              VALUES (@EstudianteId, @Actividad)", conn, transaction))
                        {
                            cmdAct.Parameters.AddWithValue("@EstudianteId", estudianteId);
                            cmdAct.Parameters.AddWithValue("@Actividad", actividad);
                            cmdAct.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit(); // Confirma todos los cambios
                }
                catch (Exception ex)
                {
                    transaction?.Rollback(); // Deshace todo si algo falla
                    // CORRECCIÓN: Se quitó "GestorEstudiantes."
                    Logger.LogError($"Insert Transaction ({est.Nombre}): {ex.Message}"); // Taller 4.2
                    throw new Exception($"Error al insertar: {ex.Message}");
                }
            }
        }

        // Taller Paso 3.2: Actualización (lógica completa)
        public static void Update(Estudiante est, List<string> actividades)
        {
            SqlTransaction transaction = null;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();

                    // 1. Actualiza al estudiante
                    using (SqlCommand cmd = new SqlCommand(
                        @"UPDATE Estudiantes SET Nombre=@Nombre, Edad=@Edad, Nota1=@Nota1, Nota2=@Nota2, Nota3=@Nota3, 
                          Genero=@Genero WHERE Id=@Id", conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@Id", est.Id);
                        cmd.Parameters.AddWithValue("@Nombre", est.Nombre);
                        cmd.Parameters.AddWithValue("@Edad", est.Edad);
                        cmd.Parameters.AddWithValue("@Nota1", est.Nota1);
                        cmd.Parameters.AddWithValue("@Nota2", est.Nota2);
                        cmd.Parameters.AddWithValue("@Nota3", est.Nota3);
                        cmd.Parameters.AddWithValue("@Genero", est.Genero);
                        cmd.ExecuteNonQuery();
                    }

                    // 2. Borra sus actividades antiguas
                    using (SqlCommand cmdDel = new SqlCommand("DELETE FROM Actividades WHERE EstudianteId = @EstudianteId", conn, transaction))
                    {
                        cmdDel.Parameters.AddWithValue("@EstudianteId", est.Id);
                        cmdDel.ExecuteNonQuery();
                    }

                    // 3. Inserta las nuevas actividades
                    foreach (var actividad in actividades)
                    {
                        using (SqlCommand cmdAct = new SqlCommand(
                            @"INSERT INTO Actividades (EstudianteId, Actividad) 
                              VALUES (@EstudianteId, @Actividad)", conn, transaction))
                        {
                            cmdAct.Parameters.AddWithValue("@EstudianteId", est.Id);
                            cmdAct.Parameters.AddWithValue("@Actividad", actividad);
                            cmdAct.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction?.Rollback();
                    // CORRECCIÓN: Se quitó "GestorEstudiantes."
                    Logger.LogError($"Update Transaction ({est.Nombre}): {ex.Message}"); // Taller 4.2
                    throw new Exception($"Error al actualizar: {ex.Message}");
                }
            }
        }

        // Taller Paso 4.1: Eliminación
        public static void Delete(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    // Gracias al "ON DELETE CASCADE" en el SQL, solo necesitamos borrar al estudiante.
                    // La base de datos se encargará de borrar sus actividades.
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Estudiantes WHERE Id=@Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // CORRECCIÓN: Se quitó "GestorEstudiantes."
                Logger.LogError($"Delete ({id}): {ex.Message}"); // Taller 4.2
                throw new Exception($"Error al eliminar: {ex.Message}");
            }
        }

        // Taller Paso 3.2: Consulta dinámica para filtrar
        public static List<Estudiante> GetFilteredEstudiantes(string genero, string nombre)
        {
            var estudiantes = new List<Estudiante>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    // Esta consulta busca por género (si se provee) Y por nombre (si se provee)
                    string query = @"SELECT Id, Nombre, Edad, Nota1, Nota2, Nota3, Genero
                                    FROM Estudiantes
                                    WHERE (@Genero IS NULL OR Genero = @Genero)
                                    AND (@Nombre IS NULL OR Nombre LIKE '%' + @Nombre + '%')";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Si la variable es nula o vacía, la reemplaza con DBNull para que el SQL la ignore
                        cmd.Parameters.AddWithValue("@Genero", string.IsNullOrEmpty(genero) ? (object)DBNull.Value : genero);
                        cmd.Parameters.AddWithValue("@Nombre", string.IsNullOrEmpty(nombre) ? (object)DBNull.Value : nombre);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                estudiantes.Add(new Estudiante
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Nombre = reader["Nombre"].ToString(),
                                    Edad = Convert.ToInt32(reader["Edad"]),
                                    Nota1 = Convert.ToDouble(reader["Nota1"]),
                                    Nota2 = Convert.ToDouble(reader["Nota2"]),
                                    Nota3 = Convert.ToDouble(reader["Nota3"]),
                                    Genero = reader["Genero"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // CORRECCIÓN: Se quitó "GestorEstudiantes."
                Logger.LogError($"GetFilteredEstudiantes ({genero}, {nombre}): {ex.Message}"); // Taller 4.2
                throw new Exception($"Error al filtrar: {ex.Message}");
            }
            return estudiantes;
        }

        // Taller Paso 4.2: Reporte
        public static string GenerarReporte()
        {
            string reporte = "Reporte de Estudiantes:\n\n";
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    // Esta consulta calcula el promedio y el estado usando SQL
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT Nombre, (Nota1 + Nota2 + Nota3)/3.0 AS Promedio, 
                          CASE WHEN (Nota1 + Nota2 + Nota3)/3.0 >= 3.0 THEN 'Aprobado' ELSE 'Reprobado' END AS Estado 
                          FROM Estudiantes", conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                reporte += $"Nombre: {reader["Nombre"]}, Promedio: {Convert.ToDouble(reader["Promedio"]):N2}, Estado: {reader["Estado"]}\n";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // CORRECIÓN: Se quitó "GestorEstudiantes."
                Logger.LogError("GenerarReporte: " + ex.Message);
                throw new Exception($"Error en reporte: {ex.Message}");
            }
            return reporte;
        }
    }
}