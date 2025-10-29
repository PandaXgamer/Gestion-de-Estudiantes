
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

	// Método de polimors
	public abstract double CalcularNotaFinal();

	public virtual void MostrarInfo()
	{
		Console.WriteLine($"{Matricula} - {Nombre} | Nota Final: {CalcularNotaFinal():F2}");
	}


}