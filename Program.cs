using System;
using Tarea2.Application;
using Tarea2.Core.Entities;

Console.WriteLine("Listado de Estudiantes:");

IConsultarEstudiantes servicioConsulta = new ConsultarEstudiantesService();
List<Estudiante> estudiantes = servicioConsulta.ObtenerTodos();

if (estudiantes.Count == 0)
{
    Console.WriteLine("No hay estudiantes registrados.");
}
else
{
    foreach (var estudiante in estudiantes)
    {
        Console.WriteLine($"Nombre: {estudiante.Nombre}, Edad: {estudiante.Edad}, Carrera: {estudiante.Carrera}, Cuatrimestre: {estudiante.Cuatrimestre}, Matricula: {estudiante.Matricula}");
    }
}
