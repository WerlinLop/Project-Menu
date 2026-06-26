using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Project_Menu
{
    class ClassGrp2
    {

        //Ejercicio 7
        public void salary()
        {
            double x, salario, horastrabajadas, tarifa, suma, numerotrabajadores;
            suma = 0;
            Console.Write("ingrese la cantidad de trabajadores: ");
            numerotrabajadores = double.Parse(Console.ReadLine());
            for (x =1; x <= numerotrabajadores; x = x + 1)
            {
                Console.WriteLine(" trabajador {0}: ", x);
                Console.Write(" horas trabajasdas: ");
                horastrabajadas = double.Parse(Console.ReadLine());
                Console.Write(" tarifa : ");
                tarifa = double.Parse(Console.ReadLine());
                Console.WriteLine("");
                salario = horastrabajadas * tarifa;
                suma = suma + salario;
            }
            Console.WriteLine("la suma de los salarios es : {0}", suma);

        }

        //Ejercicio 8

        public void tarifaPago()
        {
            double horastrabajadas, tarifa, salario; 
            Console.Write("ingrese horas trabajadas: ");
            horastrabajadas = double.Parse(Console.ReadLine()); 
            Console.Write("ingrese tarifa: ");
            tarifa = double.Parse(Console.ReadLine());
            salario = horastrabajadas * tarifa;
            Console.WriteLine("El salario del trabajador es: " + salario);

        }

        //Ejercicio 9
        public void notas()
        {
            double promedio, ca, cd, x, nota, acumuladasdesapro, acumuladasapro, acumuladas, promedioaprobadas, promediodesaprobadas;
            string resp;
            x = 1;
            ca = 0;
            cd = 0;
            acumuladas = 0;
            acumuladasapro =0;
            acumuladasdesapro = 0;
            do
            {
                Console.Write(" Introduce la nota: ");
                nota = int.Parse(Console.ReadLine());
                Console.Write(" ¿deseas ingresar otra nota?: ");
                resp = Console.ReadLine();
                Console.WriteLine("");
                if (nota <= 10.5 && nota >= 0)
                {
                    cd = cd + 1;
                    acumuladasdesapro = acumuladasdesapro + nota;
                }

                else if (nota > 10.5 && nota < 20)
                {
                    ca = ca + 1;
                    acumuladasapro = acumuladasapro + nota;
                }
                acumuladas = acumuladas + nota;

                x = cd + ca;
                promedioaprobadas = Math.Round(acumuladasapro / ca, 1);
                promediodesaprobadas = Math.Round(acumuladasdesapro / cd, 1);
                promedio = Math.Round(acumuladas / x, 1);
            }
            while (resp == "si");
            Console.Clear();
            Console.WriteLine("la cantidad de notas desaprobadas es:" + cd); 
            Console.WriteLine("la cantidad de notas aprobadas es:" +ca); 
            Console.WriteLine("el promedio de las notas aprobadas es: " + promedioaprobadas);
            Console.WriteLine("el promedio de las notas desaprobadas es:" + promediodesaprobadas);
            Console.WriteLine("el promedio final es:" + promedio); 

        }

        //Ejercicio 10
        public void sumaDigitos()
        {
            int numero, suma, residuo;
            suma = 0;
            Console.WriteLine("ingresar un numero"); 
            numero =int.Parse(Console.ReadLine());

            do
            {
                residuo = numero % 10;
                suma = suma + residuo;
                numero = (numero - (numero % 10)) / 10;
                while (numero != 0) ;
            }
            while(numero != 0);
            {
                Console.WriteLine("");
                Console.WriteLine("la suma es de los digitos es: {0}", suma);
            }
            
        }

        //Ejercicio 11
        public void bruto()
        {
            double precio, numeroarticulos, precioventa, descuento, preciobruto,iva, totalpagar;

            Console.Write("ingrese el precio: ");
            precio = double.Parse(Console.ReadLine());
            Console.Write("ingrese numero de articulos: ");
            numeroarticulos = double.Parse(Console.ReadLine());
            precioventa = precio * numeroarticulos;
            iva = Math.Round(precioventa * 0.15, 2);
            preciobruto = precioventa + iva;

            if (preciobruto >= 50)
            {
                descuento = Math.Round((preciobruto * 5) / 100, 2);
            }
            else
            {
                descuento = 0;
            }
            totalpagar = preciobruto - descuento;
            Console.WriteLine(" ");
            Console.WriteLine(" Datos de la factura" );
            Console.WriteLine(" ");
            Console.WriteLine(" Precio de venta : " + precioventa);
            Console.WriteLine(" Impuesto sobre el valor añadido (IVA) es:" + iva);
            Console.WriteLine(" Precio bruto es :" + preciobruto);
            Console.WriteLine(" Descuento es: " + descuento);
            Console.WriteLine(" Total a pagar: " + totalpagar);
        }

        //Ejercicio 12
        public void numeroNaturales()
        {
            int x, numero, positivos, negativos, pares, impares;
            pares = 0;
            impares = 0;
            positivos = 0;
            negativos = 0;
            for (x = 1; x <= 50; x = x + 1)
            {
                Console.Write("ingrese {0}° numero: ", x);
                numero = int.Parse(Console.ReadLine());
                if (numero % 2 == 0)
                {
                    pares = pares + 1;
                }
                else
                {
                    impares = impares + 1;
                }
                if (numero > 0)
                {
                    positivos = positivos + 1;
                }
                else
                {
                    negativos = negativos + 1;
                }
            }
            Console.WriteLine(" ");
            Console.WriteLine("la cantidad de numeros pares es:" + pares);
            Console.WriteLine("la cantidad de numeros impares es:" + impares);
            Console.WriteLine("la cantidad de numeros negativos es:" + positivos);
            Console.WriteLine("la cantidad de numeros positivos es: " + negativos);

        } 
               

    }
}
