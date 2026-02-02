using System.Collections.Generic;
using Tarea2.Core.Entities;

namespace Tarea2.Application
{
    public interface IConsultarEstudiantes
    {
        List<Estudiante> ObtenerTodos();
    }
}