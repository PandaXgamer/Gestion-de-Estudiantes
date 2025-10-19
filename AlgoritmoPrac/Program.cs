public class Program
{
	public static void Main()
	{
		var docente = new Docente("Juan Pérez");
		var asignatura = new Asignatura("Programación Orientada a Objetos");
		var grupoA = new Grupo("A");

		asignatura.AgregarGrupo(grupoA);
		docente.AgregarAsignatura(asignatura);

		Console.WriteLine("=== Registro de Estudiantes ===");

		// Entrada por teclado
		for (int i = 0; i < 3; i++)
		{
			Console.Write("\nNombre del estudiante: ");
			string nombre = Console.ReadLine();
			Console.Write("Matrícula: ");
			int matricula = int.Parse(Console.ReadLine());
			Console.Write("Tipo (1=Presencial, 2=Distancia): ");
			int tipo = int.Parse(Console.ReadLine());

			Estudiante est = tipo == 1 ?
				new EstudiantePresencial(nombre, matricula) :
				new EstudianteDistancia(nombre, matricula);

			grupoA.AgregarEstudiante(est);
		}

		Console.WriteLine("\n=== Registro de Notas ===");
		foreach (var est in grupoA.GetType()
			.GetField("estudiantes", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
			.GetValue(grupoA) as List<Estudiante>)
		{
			Console.WriteLine($"\nEstudiante: {est.Nombre}");
			Console.Write("Nota Examen: ");
			est.NotaExamen = double.Parse(Console.ReadLine());
			Console.Write("Nota Práctica: ");
			est.NotaPractica = double.Parse(Console.ReadLine());
		}

		docente.MostrarAsignaturas();
	}
}