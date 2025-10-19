using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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