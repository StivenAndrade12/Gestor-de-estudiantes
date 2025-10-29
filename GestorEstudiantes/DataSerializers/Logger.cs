using System;
using System.IO;

// Taller Paso 4.1: Crear Logger.cs
// CORRECCIÓN: El namespace debe ser DataSerializers para que DbSerializer pueda verlo.
namespace DataSerializers
{
    public static class Logger
    {
        // Guarda el log en la carpeta de la aplicación (ej: .../bin/Debug/log.txt)
        private static readonly string logPath = "log.txt";

        public static void LogError(string message)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(logPath, true))
                {
                    writer.WriteLine($"[{DateTime.Now}] ERROR: {message}");
                }
            }
            catch
            {
                // Evitar que un error en el logger detenga la aplicación
            }
        }
    }
}