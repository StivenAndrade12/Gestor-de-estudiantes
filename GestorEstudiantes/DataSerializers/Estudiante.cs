using System;
using System.Collections.Generic;

namespace DataSerializers
{
    // Taller Paso 1.2: Actualizar la clase Estudiante
    public class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public double Nota1 { get; set; }
        public double Nota2 { get; set; }
        public double Nota3 { get; set; }
        public string Genero { get; set; }

        // Propiedad calculada para el promedio
        public double Promedio
        {
            get { return (Nota1 + Nota2 + Nota3) / 3.0; }
        }

        // Propiedad calculada para el estado
        public string Estado
        {
            get { return Promedio >= 3.0 ? "Aprobado" : "Reprobado"; }
        }
    }
}

