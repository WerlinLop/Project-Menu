using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Project_Menu
{
    class ClassGrp5
    {

        //ejercicio 25
        public void hipotenusa() 
        {
            double catetoa, catetob, hipotenusa;
            Console.Write("Ingrese primer cateto: ");
            catetoa =
            double.Parse(Console.ReadLine());
            Console.Write("Ingrese segundo cateto: ");
            catetob = double.Parse(Console.ReadLine());
            hipotenusa = Math.Round(Math.Pow(Math.Pow(catetoa, 2) +
            Math.Pow(catetob, 2), 0.5), 2);
            Console.WriteLine("");
            Console.WriteLine("La hipotenusa es: {0}", hipotenusa);

        }

        //Ejercicio 26
        public void circuferencia()
        {
            double pi, radio, area, volumen, longitud;
            pi = 3.14;
            Console.Write("Ingrese el radio de la circunferencia: ");
            radio = int.Parse(Console.ReadLine());
            longitud = 2 * pi * radio;
            area = Math.Round(pi * Math.Pow(radio, 2), 2);
            volumen = Math.Round((4 / 3) * pi * Math.Pow(radio, 3), 2);
            Console.WriteLine("");
            Console.WriteLine("Longitud de la circunferencia:" + longitud); 
            Console.WriteLine("Area de la circunferencia: " + area); 
            Console.WriteLine("Volumen de la circunferencia: " + volumen);

        }
        // Ejercicio 27
        public void retaurat()
        {
            double consumo, descuento, total, c;
             c = 1;
            total = 0;
            do
            {

                c = c + 1;
                Console.Write("Ingrese {0}° consumo: ", c - 1);
                consumo = double.Parse(Console.ReadLine());
                if (consumo > 130)
                {
                    descuento = consumo* 0.15;
                    
                }
                else
                {
                    descuento = 0;
                    
                }
                consumo = consumo - descuento;
                total = total + consumo;

            }
            while (c <= 130) ;
            Console.WriteLine(""); 
            Console.WriteLine("El total de los consumos es:"+ total); 
            Console.WriteLine("FIN DEL PROCESO"); 

        }

        // Ejercicio 28
        public void primerosNumeros()
        {
            int numero, suma, x;
            suma = 0;

            Console.Write("Ingrese el numero enesimo: ");
            numero = int.Parse(Console.ReadLine());
            if (numero < 8)
            {
                Console.WriteLine("");
                Console.WriteLine("Error el numero ingresado es menor a 8");
            }
            else
            {
                for (x =8; x <= numero; x = x + 1)
                {
                    suma = suma + x;
                }
                Console.WriteLine("");
                Console.WriteLine("La suma de la serie de rango 8 hasta { 0}, con un incremento de 1 es: { 1}", numero, suma);
            }

        }
        //Ejercicio 29
        public void companiaBarner()
        {
            double caja, egreso, cont, totalegresos, restocaja;
            totalegresos = 0;
            caja = 371;
            cont = 0;

            do

            {



                cont = cont + 1;
                Console.Write("Ingrese {0} egreso: ", cont);   
                egreso=  double.Parse(Console.ReadLine()); 
                totalegresos = totalegresos + egreso;
                restocaja = caja - totalegresos;
            }
            while (egreso != -1);
                Console.WriteLine("");
                Console.WriteLine("El total de egresos es: {0}",
                totalegresos + 1);
            Console.WriteLine("Lo sobrante en caja es: {0}",
            restocaja - 1);
            
        }

        //Ejercicio 30
        public void formulario()
        {
            double nota1, nota2, promedio;
            Console.Write("ingrese primera nota: ");
            nota1 = double.Parse(Console.ReadLine());
            double.Parse(Console.ReadLine()); 
            Console.Write("ingrese seunda nota: ");
            nota2 = double.Parse(Console.ReadLine());
            double.Parse(Console.ReadLine());
            promedio= (nota1 + nota2) / 2;
            if (nota1 >= 0 && nota1 <= 20 && nota2 >= 0 && nota2 <= 20)
            {

                if (promedio >= 10.5 && promedio <= 20)
                {
                    Console.WriteLine("");

                    Console.WriteLine("Promedio:" + promedio);
                    Console.WriteLine("aprobado");
                }
                else
                {
                    Console.WriteLine("");
                    Console.WriteLine("Promedio: " + promedio);
                    Console.WriteLine("desaprobado");

                }
            }
            else
            {
                Console.WriteLine("");
                Console.WriteLine("EROR... Las notas ingresadas no encuentran en la escala vigesimal(0 - 20)");
            }
            
        }

    }
}
