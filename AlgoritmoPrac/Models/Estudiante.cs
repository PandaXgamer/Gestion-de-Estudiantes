using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public abstract class Estudiante
{
	public string Nombre { get; set; }
	public int Matricula { get; set; }
	public double NotaExamen { get; set; }
	public double NotaPractica { get; set; }

	protected Estudiante(string nombre, int matricula)
	{
		Nombre = nombre;
		Matricula = matricula;
	}

	// Método polimórfico
	public abstract double CalcularNotaFinal();

	public virtual void MostrarInfo()
	{
		Console.WriteLine($"{Matricula} - {Nombre} | Nota Final: {CalcularNotaFinal():F2}");
	}
}