

public class EstudiantePresencial : Estudiante
{
	public EstudiantePresencial(string nombre, int matricula)
		: base(nombre, matricula) { }


	//calculo de notas
	public override double CalcularNotaFinal()
	{
		return (NotaExamen * 0.7) + (NotaPractica * 0.3);
	}
}