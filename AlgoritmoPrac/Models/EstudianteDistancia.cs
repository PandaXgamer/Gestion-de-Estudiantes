using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class EstudianteDistancia : Estudiante
{
	public EstudianteDistancia(string nombre, int matricula)
		: base(nombre, matricula) { }

	public override double CalcularNotaFinal()
	{
		return (NotaExamen * 0.6) + (NotaPractica * 0.4);
	}
}
