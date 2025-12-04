using AdventOfCode25.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode25.Dias.Dia1
{
    public class Dia1
    {
        
            public static int Parte1(string rutaInput)
            {
                var lineas = new List<string>(File.ReadAllLines(rutaInput));
                var posicion = 50;
                var posicionClave = 0;
                var contadorPosicionClave = 0;

                foreach (var linea in lineas)
                {
	                var movimiento = Movimiento.CrearMovimiento(linea);
	                posicion = movimiento.AplicarMovimiento(posicion);
	                if (posicion == posicionClave) contadorPosicionClave++;
                }



                return contadorPosicionClave;
            }

            public static int Parte2(string rutaInput)
            {
	            var lineas = new List<string>(File.ReadAllLines(rutaInput));
                Console.WriteLine(File.ReadAllText(rutaInput));
	            var posicion = 50;
	            var contadorPosicionClave = 0;
	            foreach (var linea in lineas)
	            {
		            var movimiento = Movimiento.CrearMovimiento(linea);
		            var posicionActualizada = movimiento.AplicarMovimiento(posicion);
		            contadorPosicionClave += movimiento.VecesQuePasaPorPosicionClave(posicion);

		            posicion = posicionActualizada;
	            }

	            return contadorPosicionClave;
            }
            
    }
}
