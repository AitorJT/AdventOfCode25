
using AdventOfCode25.Dias.Dia1;
using AdventOfCode25.Helpers;

internal class Program
{
	private static void Main(string[] args)
	{
		const int dia = 1;
		string rutaInput = Helper.GetInputFilePath(dia);
		//Console.WriteLine(rutaInput);
		var resultado = Dia1.Parte2(rutaInput);

		Console.WriteLine(resultado);
	}
}