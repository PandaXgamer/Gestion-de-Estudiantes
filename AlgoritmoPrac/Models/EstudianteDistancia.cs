

public class EstudianteDistancia : Estudiante
{
	public EstudianteDistancia(string nombre, int matricula)
		: base(nombre, matricula) { }


	//calculo de notas

	public override double CalcularNotaFinal()
	{
		return (NotaExamen * 0.6) + (NotaPractica * 0.4);
	}
}
