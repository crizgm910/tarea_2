using System.Collections.Generic;
using Tarea2.Core.Entities;

namespace Tarea2.Application
{
    public class ConsultarEstudiantesService : IConsultarEstudiantes
    {
        public List<Estudiante> ObtenerTodos()
        {
            return new List<Estudiante>
            {
                new Estudiante { Nombre = "Juan Perez", Edad = 20, Carrera = "Software", Cuatrimestre = "5to", Matricula = "2022-0001" },
                new Estudiante { Nombre = "Maria Lopez", Edad = 21, Carrera = "Redes", Cuatrimestre = "6to", Matricula = "2021-0002" },
                new Estudiante { Nombre = "Pedro Ramirez", Edad = 19, Carrera = "Multimedia", Cuatrimestre = "4to", Matricula = "2023-0003" }
            };
        }
    }
}