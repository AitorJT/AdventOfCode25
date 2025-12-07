using AdventOfCode25.Dias.Dia1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AdventOfCode25.Dias.Dia2
{
	public class Producto
	{
		public long IdInicio { get; set; }
		public long IdFinal { get; set; }

		public static Producto CrearProducto(string producto)
		{
			var partesProducto = producto.Split('-');
			return new Producto
			{
				IdInicio = long.Parse(partesProducto[0]),
				IdFinal = long.Parse(partesProducto[1])
			};
		}

		public static List<long> ObtenerIdsInvalidas(Producto producto)
		{
			var idsInvalidas = new List<long>();

			for (long id = producto.IdInicio; id <= producto.IdFinal; id++)
			{
				if (!EsIdValida(id))
					idsInvalidas.Add(id);
			}

			return idsInvalidas;
		}
		public static List<long> ObtenerIdsInvalidasParteDos(Producto producto)
		{
			var idsInvalidas = new List<long>();

			for (long id = producto.IdInicio; id <= producto.IdFinal; id++)
			{
				if (!EsIdValidaParteDos(id))
					idsInvalidas.Add(id);
			}

			return idsInvalidas;
		}
		public static bool EsIdValida(long id)
		{
			var cadena = id.ToString();
			var longitudCadena = cadena.Length; 

			if (longitudCadena % 2 != 0)
				return true;

			string primeraMitad = cadena.Substring(0, longitudCadena / 2);
			string segundaMitad = cadena.Substring(longitudCadena / 2);

			return primeraMitad != segundaMitad;
			//for (var longitud = 2; longitud <= longitudCadena / 2; longitud++)
			//{
			//	for( var i = 0; i <= longitudCadena - longitudCadena; i++ )
			//	{
			//		var sub = cadena.Substring(i, longitud);
			//		//Buscar si existe este substring en otra posicion superior
			//		var posicionSegundaOcurrencia = cadena.IndexOf(sub, i + longitud, StringComparison.Ordinal);
			//		//Si da -1 significa que no existe
			//		if (posicionSegundaOcurrencia != -1) return false;
			//	}
			//}
			//return true;
		}
		public static bool EsIdValidaParteDos(long id)
		{
			var cadena = id.ToString();
			var longitudCadena = cadena.Length;

			for (var longitudPatron = 1; longitudPatron <= longitudCadena / 2; longitudPatron++)
			{
				if (longitudCadena % longitudPatron != 0)
					continue;

				var patron = cadena.Substring(0, longitudPatron);
				var repeticiones = longitudCadena / longitudPatron;
				
				var reconstruida = string.Concat(Enumerable.Repeat(patron, repeticiones));

				// Si coincide con la cadena original → es inválido
				if (reconstruida == cadena)
					return false;
			}

			return true;
			
		}
	}
}
