using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Project_Menu
{
    //Grupo 1
     class ClassGrp1
    {
        //Ejercicio 1
        public void horasExtras()
        {
            double tarifa, horastrabajadas, horasextra, salario, tarifaextra;
            Console.WriteLine("ingrese horas trabajadas");
            horastrabajadas = double.Parse(Console.ReadLine());
            Console.WriteLine("ingrese tarifa");
            tarifa = double.Parse(Console.ReadLine());
            if (horastrabajadas <= 40 && horastrabajadas >= 0)
            {
                salario = horastrabajadas * tarifa;
                Console.WriteLine("el salario es: " + salario);
            }

            else if (horastrabajadas > 40)
            {
                horasextra = horastrabajadas - 40;
                tarifaextra = tarifa + 0.5 * tarifa;
                salario = horasextra * tarifaextra + 40 * tarifa;
                Console.WriteLine("el salario es:" + salario);
            }

            else

            {
                Console.WriteLine("las Horas trabajadas no pueden ser negativas!");

            }

           
        }


        // Ejercicio 2
        public void Descuento10()
        {
            double sueldo, sueldoneto, descuento; Console.WriteLine("ingrese el sueldo");
            sueldo =
            double.Parse(Console.ReadLine());
            if (sueldo <= 1000 && sueldo >= 0)
            {
                descuento = sueldo * 0.1; sueldoneto = sueldo
                -
                descuento;
                Console.WriteLine("el descuento es: {0} y el sueldo neto es:", descuento, sueldoneto);
            }
            else if (sueldo <= 2000 && sueldo >= 0)
            {
                descuento = (sueldo - 1000) * 0.05 + (1000 * 0.1);
                sueldoneto = sueldo - descuento;
                Console.WriteLine("el descuento es: {0} y el sueldo neto es {1}", descuento, sueldoneto);


            }
            else if (sueldo > 2000)
            {
                descuento = (sueldo - 2000) * 20.3 + (1000 * 0.05) + (1000 * 0.10);
                sueldoneto = sueldo - descuento;
                Console.WriteLine("el descuento es: {0} y el sueldo neto es {1}", descuento, sueldoneto);
            }

            else
            {
                Console.WriteLine("error el sueldo no puede ser negativo");
                Console.ReadLine();
            }

        }

        //Ejercicio 3
        public  void DescuentoEje3()
        {
            double monto, descuento;
            Console.WriteLine("ingrese monto");
            monto
            =
            double.Parse(Console.ReadLine());
            if (monto > 100)
            {
                descuento = monto * 0.1;
                Console.WriteLine("el monto {0} tiene un descuento del {1}", monto, descuento);
            }
            else if (monto <= 100 && monto > 0)
            {
                descuento = monto * 0.2;

                Console.WriteLine("el monto {0} tiene un descuento del {1}", monto, descuento);
            }
            else
            {
                Console.WriteLine("error el monto no puede ser negativo");
            }
            Console.WriteLine("error el monto no puede ser negativo");


        }

        // Ejercicio 4
        public void segundos()
        {
            int tiemposegundos, minutos, segundosrestantes;
            Console.WriteLine("ingrese el tiempo en segundos");
            tiemposegundos = int.Parse(Console.ReadLine());

            if (tiemposegundos < 60 && tiemposegundos > 0)
            {
                segundosrestantes = 60 - tiemposegundos;
                Console.WriteLine("Le falta {0} segundos para convertirse en minuto",
                segundosrestantes);
            }
            else if (tiemposegundos >= 60)
            {
                minutos = (tiemposegundos - (tiemposegundos % 60)) / 60;

                segundosrestantes = tiemposegundos % 60;
                Console.WriteLine("equivale a {0} minutos y le faltan {1} segundos para convertirse en minuto", minutos, segundosrestantes);
            }
            else
            {
                Console.WriteLine("la cantidad de segundos debe ser un numero positivo");

            }
        }

        //Ejercicio 5
        public void diasHoras()
        {
            int tiempo, dias, horas, minutos, x;
            Console.WriteLine("ingrese un tiempo en minutos");
            tiempo = int.Parse(Console.ReadLine());
            if (tiempo >= 0)
            {
                dias = (tiempo - (tiempo % 60)) / 1440;
                x = tiempo % 1440;
                horas = (x - (x % 60)) / 60;
                minutos = x % 60;
                Console.WriteLine("equivale a {0} dias con {1} horas y {2} minutos", dias, horas, minutos);
            }
            else
            {
                Console.WriteLine("el tiempo no puede ser negativo");
            }

        }

        // EJercicio 6
        public void sumadeN()
        {
            int x, numero, suma;
            Console.Write("ingrese el numero N :");
            numero = int.Parse(Console.ReadLine());
            suma = 0;
            for (x = 1; x <= numero; x = x + 1)
            {
                suma = suma + x;
                Console.WriteLine("n{0}: {1}", x, x);
            }
            Console.WriteLine("");
            Console.WriteLine("La suma de la serie es: {0}", suma);

        }

    }     
}
