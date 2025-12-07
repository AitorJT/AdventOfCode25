
using AdventOfCode25.Dias.Dia1;
using AdventOfCode25.Dias.Dia2;
using AdventOfCode25.Helpers;

internal class Program
{
	private static void Main(string[] args)
	{
		const int dia = 2;
		string rutaInput = Helper.GetInputFilePath(dia);
		//Console.WriteLine(rutaInput);
		var resultado = Dia2.Parte2(rutaInput);

		Console.WriteLine(resultado);
	}
}