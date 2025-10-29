using System;
using System.Collections.Generic;
using System.Reflection;

public class Program
{
	public static void Main()
	{
		var docente = new Docente("Juan Pérez");
		var asignatura = new Asignatura("Programación Orientada a Objetos");
		var grupoA = new Grupo("A");

		asignatura.AgregarGrupo(grupoA);
		docente.AgregarAsignatura(asignatura);

		Console.WriteLine("Registro de Estudiantes ");

		// Entrada de estudiantes
		for (int i = 0; i < 3; i++)
		{
			Console.Write("\nNombre del estudiante: ");
			string nombre = Console.ReadLine();
			Console.Write("Matrícula: ");
			int matricula = int.Parse(Console.ReadLine());
			Console.Write("Tipo (1=Presencial, 2=Virtual): ");
			int tipo = int.Parse(Console.ReadLine());

			Estudiante est = tipo == 1 ?
				new EstudiantePresencial(nombre, matricula) :
				new EstudianteDistancia(nombre, matricula);

			grupoA.AgregarEstudiante(est);
		}

		Console.WriteLine("\n=== Registro de Notas ===");

		
		Type tipoGrupo = grupoA.GetType();

		
		FieldInfo campoEstudiantes = tipoGrupo.GetField("estudiantes", BindingFlags.NonPublic | BindingFlags.Instance);

		if (campoEstudiantes != null)
		{
			//Obtener el valor del campo
			var lista = campoEstudiantes.GetValue(grupoA) as List<Estudiante>;

			if (lista != null)
			{
				
				foreach (var est in lista)
				{
					Console.WriteLine($"\nEstudiante: {est.Nombre}");
					Console.Write("Nota Examen: ");
					est.NotaExamen = double.Parse(Console.ReadLine() ?? "0");
					Console.Write("Nota Práctica: ");
					est.NotaPractica = double.Parse(Console.ReadLine() ?? "0");
				}
			}
			else
			{
				Console.WriteLine("No se pudo obtener la lista de estudiantes");
			}
		}
		else
		{
			Console.WriteLine("No se encontró el campo estudiantes en la clase Grupo.");
		}

		// Mostrar datos finales del docente
		docente.MostrarAsignaturas();
	}
}
