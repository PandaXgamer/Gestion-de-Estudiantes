using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Asignatura
{
	public string Nombre { get; set; }
	private List<Grupo> grupos = new List<Grupo>();

	public Asignatura(string nombre)
	{
		Nombre = nombre;
	}

	public void AgregarGrupo(Grupo grupo) => grupos.Add(grupo);

	public void MostrarReporte()
	{
		Console.WriteLine($"\n===== Reporte de Asignatura: {Nombre} =====");
		foreach (var g in grupos)
		{
			g.MostrarListado();
			Console.WriteLine($"Porcentaje de aprobados: {g.CalcularPorcentajeAprobados():F2}%\n");
		}
	}
}