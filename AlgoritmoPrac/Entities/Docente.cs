

public class Docente
{
	public string Nombre { get; set; }
	private List<Asignatura> asignaturas = new List<Asignatura>();

	public Docente(string nombre)
	{
		Nombre = nombre;
	}

	public void AgregarAsignatura(Asignatura asignatura)
	{
		asignaturas.Add(asignatura);
	}

	public void MostrarAsignaturas()
	{
		foreach (var a in asignaturas)
			a.MostrarReporte();
	}
}