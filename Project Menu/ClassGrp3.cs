using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Project_Menu
{
    class ClassGrp3
    {

        // Ejercicio 13

            public void factorial()
            {
                int numero, factorial, i;
                Console.WriteLine("Ingrese Numero: ");
                numero = int.Parse(Console.ReadLine());
                factorial = 1;
                for (i = 1; i <= numero; i++) 
                factorial = factorial * i; //factorial *= 1
                Console.WriteLine("");
                Console.WriteLine("Factorial: ");
                Console.WriteLine(" {0}! = {1} ", numero, factorial);

            }

            //Ejercicio 14
            public void media()
            {
                double suma, media, x, numero;
                suma = 0;
                for (x = 1; x <= 100; x = x + 1)
                {
                    Console.WriteLine("ingrese {0} numeros: ", x);
                    numero = double .Parse(Console.ReadLine());
                    suma = suma + numero;
                }
                media = Math.Round(suma/100, 2);
                Console.WriteLine(" ");
                Console.WriteLine("la media de los 100 numeros ingresados es: " + media);
        
            }

        //Ejercicio 15
        public void numeroPares()
        {
            int suma, producto, x;
            suma = 0;
            producto = 1;
            for (x = 20; x <= 30; x = x + 2)
            {
                suma = suma + x;
                producto = producto * x;
            }
            Console.WriteLine("Rango : numeros pares del 20 al 30");
            Console.WriteLine("");
            Console.WriteLine("La suma es:" + suma); 
            Console.WriteLine("El producto es:" + producto);


        }

        //Ejercicio 16

        public void deporte()
        {
            // ejercicio 31

            // Hacer un programa que clasifique 400 personas según el deporte que
            // practica. Los deportes son: ajedrez, futbol, voley y básquet.

            string deporte;
            int vole, fut, aje, basq, c;

            vole = 0;
            fut = 0;
            aje = 0;
            basq = 0;
            c = 0;

            Console.WriteLine("LOS DEPORTES A INGRESAR PUEDEN SER FUTBOL, BASQUET, VOLEY Y AJEDREZ");

            do
            {
                c = c + 1;

                Console.Write("Ingrese deporte del {0}° alumno: ", c);

                deporte = Console.ReadLine();

                if (deporte == "voley")
                {
                    vole = vole + 1;
                }
                else if (deporte == "futbol")
                {
                    fut = fut + 1;
                }
                else if (deporte == "basquet")
                {
                    basq = basq + 1;
                }
                else if (deporte == "ajedrez")
                {
                    aje = aje + 1;
                }
                else
                {
                    Console.WriteLine("error deporte no valido");
                }

            } while (c <= 10);

            Console.WriteLine("");
            Console.WriteLine("cantidad de voley: " + vole);
            Console.WriteLine("cantidad de futbol: " + fut);
            Console.WriteLine("cantidad de basquet: " + basq);
            Console.WriteLine("cantidad de ajedrez: " + aje);

            
        }
        
        //Ejercicio 17
        public void braulio()
        {
            

            // Braulio organiza una fiesta en la cual una computadora controla el
            // ingreso mediante 5 claves. Si se ingresa al menos una clave incorrecta,
            // esta imprimirá "TE EQUIVOCASTE DE FIESTA" y no permitirá el ingreso.
            // Si las 5 claves son correctas imprimirá "BIENVENIDO A LA FIESTA".

            // Las claves son:
            // 1: "TIENES"
            // 2: "QUE SER"
            // 3: "INVITADO"
            // 4: "PARA"
            // 5: "INGRESAR"

            string c1, c2, c3, c4, c5;

            // La clave correcta es:
            // c1 = "tienes"
            // c2 = "que ser"
            // c3 = "invitado"
            // c4 = "para"
            // c5 = "ingresar"

            Console.Write("Ingrese primera clave: ");
            c1 = Console.ReadLine();

            if (c1 != "tienes")
            {
                Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
            }
            else
            {
                Console.Write("Ingrese segunda clave: ");
                c2 = Console.ReadLine();

                if (c2 != "que ser")
                {
                    Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
                }
                else
                {
                    Console.Write("Ingrese tercera clave: ");
                    c3 = Console.ReadLine();

                    if (c3 != "invitado")
                    {
                        Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
                    }
                    else
                    {
                        Console.Write("Ingrese cuarta clave: ");
                        c4 = Console.ReadLine();

                        if (c4 != "para")
                        {
                            Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
                        }
                        else
                        {
                            Console.Write("Ingrese quinta clave: ");
                            c5 = Console.ReadLine();

                            if (c5 != "ingresar")
                            {
                                Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
                            }
                            else
                            {
                                Console.WriteLine("");
                                Console.WriteLine("BIENVENIDO A LA FIESTA");
                            }
                        }
                    }
                }
            }

           
        }

        //Ejercicio 18
        public void primeraVocal()
        {
            string caracter;
            int x;
            x = 1;
            do
            {
                Console.WriteLine("ingrese caracter");
                caracter = Console.ReadLine();
                if (caracter.Equals("a") || (caracter.Equals("e")) || (caracter.Equals("i")) || (caracter.Equals("o")) || (caracter.Equals("u")))
                    x = 0;
            }
            while (x == 1);
            Console.WriteLine("");
            Console.WriteLine("La primera vocal ingresada fue:" + caracter);

        }

    }
}
