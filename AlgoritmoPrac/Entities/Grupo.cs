

using AlgoritmoPrac.Models;

public class Grupo
{
	public string Nombre { get; set; }
	private List<Estudiante> estudiantes = new List<Estudiante>();

	public Grupo(string nombre)
	{
		Nombre = nombre;
	}

	public OperationResult AgregarEstudiante(Estudiante estudiante)
	{
		if (estudiante == null)
			return OperationResult.Fail("El estudiante no puede ser nulo.");

		estudiantes.Add(estudiante);
		return OperationResult.Ok($"Estudiante {estudiante.Nombre} agregado al grupo {Nombre}.");
	}

	public OperationResult RegistrarNotas(int matricula, double examen, double practica)
	{
		var est = estudiantes.FirstOrDefault(e => e.Matricula == matricula);
		if (est == null)
			return OperationResult.Fail("No se encontró el estudiante.");

		est.NotaExamen = examen;
		est.NotaPractica = practica;
		return OperationResult.Ok("Notas registradas correctamente.", est);
	}

	public void MostrarListado()
	{
		Console.WriteLine($"\n--- Grupo {Nombre} ---");
		foreach (var e in estudiantes)
			e.MostrarInfo();
	}

	public double CalcularPorcentajeAprobados()
	{
		if (estudiantes.Count == 0) return 0;
		int aprobados = estudiantes.Count(e => e.CalcularNotaFinal() >= 70);
		return (aprobados * 100.0) / estudiantes.Count;
	}
}