using System;
using System.Collections.Generic;
using System.Text;

namespace Project_Menu
{
    class ClassGrp4
    {

        // Ejercicio 19
        public void parteFraccionarias()
        {
            double numero, pf;
            Console.WriteLine("ingrese un numero");
            numero = double.Parse(Console.ReadLine());
            pf = Math.Truncate(numero);
            if (numero == pf)
                Console.WriteLine("no tiene parte fraccionaria");
            else
                Console.WriteLine("tiene parte fraccionaria");

        }

        //Ejercicio 20 

        public void coeficientes()
        {
            Console.Title = "Soluciones de la ecuaciones Cuadraticas.";
            double coefA, coefB, coefC, disc, s1, s2, s3, raiz1, raiz2, raizima1, raizima2;
            Console.WriteLine("Dadas las ecuaciones aX2 + bx + c  = 0 Ingrese los coeficinetes " +
                "a,b,c para calcular los posibles valores de x");
            Console.WriteLine();
            Console.WriteLine("Ingrese el coeficiente de A: ");
            coefA = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el COeficiente de B: ");
            coefB = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el coeficiente de C: ");
            coefC = double.Parse(Console.ReadLine());
            disc = Math.Pow(coefB, 2) - 4 * coefA* coefC;

            if (coefA == 0)
                Console.WriteLine("Esta no es una ecuacion Cuadratica coeficiente 'a' debe ser diferente de 0");
            else
                if (disc > 0)
                {
                    s1 = Math.Round((-coefB + Math.Pow(disc, 0.5)) / (2 * coefA), 2);
                    s2 = Math.Round((-coefB - Math.Pow(disc, 0.5)) / (2 * coefA), 2);

                    Console.WriteLine("el discriminante es positivo y se han obtenidos las siguentes" +
                        "soluciones : x1 =  {0} y x2 = {1}", s1, s2);
                }
                else if (disc == 0)
                {
                    s3 = Math.Round((-coefB / (2 * coefA)), 2);
                    Console.WriteLine("El discriminate es 0 se obtiene las siguentes soluciones: " +
                        "s = {0}", s3);
                }
                else if ((4 * coefA * coefC) > (Math.Pow(coefB, 2))) 
                {
                    raiz1 = Math.Round(-coefB / (2 * coefA), 3);
                    raizima1 = Math.Round(Math.Sqrt((4 * coefA * coefC) - Math.Pow(coefB, 2)) / (2 * coefA), 4);
                    raiz2 = Math.Round(-coefB / (2 * coefA), 3);
                    raizima2 = Math.Round(-Math.Sqrt((4 * coefA * coefC) - Math.Pow(coefB, 2)) / (2 * coefA), 4);
                    Console.WriteLine("discriminante es {0} se obtiene las siguientes " +
                        "raices imaginarias: x1 = {1}+i ({2}), x2 = {3}+i ({4})", disc, raiz1, raizima1, raiz2,raizima2);
                }

        }

        // ejercicio 21
        public void contadores()
        {
            double num1, num2, c, suma, resta, multiplicacion, division;
            c = 0;
            do
            {
                c = c + 1;
                Console.WriteLine("PROCESO N° {0}:", c);
                Console.Write("ingrese primer numero: ");
                num1 = double.Parse(Console.ReadLine()); 
                Console.Write("ingrese segundo numero: ");
                num2 = double.Parse(Console.ReadLine());
                suma = num1 + num2;
                resta = num1 -num2;
                multiplicacion = num1 * num2;

                division = Math.Round(num1 / num2, 2);
                Console.WriteLine("") ;
                Console.WriteLine("La suma es:" +suma); 
    
                Console.WriteLine("La resta es :" +resta); 
    
                Console.WriteLine("La multiplicacion es: " + multiplicacion); 
                Console.WriteLine("La division es: " + division);
                Console.WriteLine(" ");
            }
            while (c <= 9);
            Console.WriteLine("final del proceso");

        }

        //Ejercicio 22
        public void cubo()
        {
            double numero, c, cubo, raizcuadrada; ;
            c = 0;
            do
            {
                c = c + 1;
                Console.WriteLine("PROCESO N° {0}:" + c);
                Console.Write("ingrese un numero: ");
                numero = double.Parse(Console.ReadLine());
                if (numero != 0)
                {
                    cubo = Math.Pow(numero, 3);
                    raizcuadrada = Math.Round(Math.Pow(numero, 0.5), 2);
                    Console.WriteLine("El cubo es:" + cubo);
                    Console.WriteLine("La raiz cuadrada es: " + raizcuadrada);
                    Console.WriteLine("");
                }

            } while (numero != 0);
            Console.WriteLine("");
            Console.WriteLine("FINAL DEL PROCESO");
        }

        //Ejercicio 23
        public void Calculadora()
        {
            double num1, num2, c, suma, resta, multiplicacion, division;
            c = 0;
            do
            {
                c = c + 1;
                Console.WriteLine("PROCESO N° {0}:", c);
                Console.Write("ingrese primer numero: ");
                num1 = double.Parse(Console.ReadLine());
                if (num1 != 0)
                {
                    Console.Write("ingrese segundo numero: "); 
                    num2 = double.Parse(Console.ReadLine());
                    suma = num1 + num2;
                    resta =num1 -num2;
                    multiplicacion = num1 * num2;
                    division =Math.Round(num1 / num2, 2);
                    Console.WriteLine("");
                    Console.WriteLine("La suma es:" + suma); 
                    Console.WriteLine("La resta es :" + resta); 
                    Console.WriteLine("La multiplicacion es: " + multiplicacion);
                    Console.WriteLine("La division es:" + division);
                    Console.WriteLine(" "); 
                }
            }
            while (num1 != 0);
            Console.WriteLine(" ");
            Console.WriteLine("FINAL DEL PROCESO");

        }

        //Ejercicio 24
        public void area() 
        {
            double ladoa, ladob, ladoc, sm, areatriangulo; 
            Console.Write("ingrese lado A: ");
            ladoa =double.Parse(Console.ReadLine());
            Console.Write("ingrese lado B: ");
            ladob = double.Parse(Console.ReadLine());
            Console.Write("ingrese lado C: ");
            ladoc = double.Parse(Console.ReadLine());
            sm = (ladoa + ladob + ladoc) / 2;

            areatriangulo = Math.Round(Math.Pow(sm * (sm - ladoa) * sm * (sm - ladob) * sm * (sm - ladoc), 0.5), 2);

            Console.WriteLine("El area del triangulo es: " + areatriangulo);

        }
    }
}
