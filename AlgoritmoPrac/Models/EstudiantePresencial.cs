using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class EstudiantePresencial : Estudiante
{
	public EstudiantePresencial(string nombre, int matricula)
		: base(nombre, matricula) { }

	public override double CalcularNotaFinal()
	{
		return (NotaExamen * 0.7) + (NotaPractica * 0.3);
	}
}