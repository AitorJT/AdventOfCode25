using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode25.Dias.Dia1
{
	public class Movimiento
	{
		public char Direccion {  get; set; }
		public int Cantidad { get; set; }

		private const int PosicionMinima = 0;
		private const int PosicionMaxima = 99;
		private const int PosicionClave = 0;


		public static Movimiento CrearMovimiento(string linea)
		{

			return new Movimiento
			{
				Direccion = linea[0],
				Cantidad = int.Parse(linea[1..])
			};
		}

		public int AplicarMovimiento(int posicionActual)
		{

			int posicionCalculada = Direccion == 'L'
				? posicionActual - Cantidad
				: posicionActual + Cantidad;
			
			return AjustarPosicion(posicionCalculada);
		}
		private int AjustarPosicion(int posicion)
		{
			int rango = PosicionMaxima - PosicionMinima + 1;
			int ajuste = (posicion - PosicionMinima) % rango;
			int posicionAjustada = ajuste < 0
				? ajuste + rango + PosicionMinima
				: ajuste + PosicionMinima;

			
			
			return posicionAjustada;
		}

		public int VecesQuePasaPorPosicionClave(int inicio)
		{
			return ContarVueltasPorPosicionClave(inicio, Cantidad, Direccion);
		}
		public int ContarVueltasPorPosicionClave(int inicio, int cantidad, char direccion)
		{
			int total = 0;

			int pos = inicio;

			for (int i = 0; i < cantidad; i++)
			{
				pos = direccion == 'R' ? pos + 1 : pos - 1;

				if (pos > 99) pos = 0;
				if (pos < 0) pos = 99;

				if (pos == PosicionClave)
					total++;
			}

			return total;
		}
	}
}
