using Project_Menu;
using System;
using System.Data;
using System.Security.Cryptography.X509Certificates;

namespace Menu;

class Menu
{
    static void Main()
    {
        ClassGrp1 Grupo1 = new ClassGrp1();
        ClassGrp2 Grupo2 = new ClassGrp2();
        ClassGrp3 Grupo3 = new ClassGrp3();
        ClassGrp4 Grupo4 = new ClassGrp4();
        ClassGrp5 Grupo5 = new ClassGrp5();

        bool mostrar = true;

        while (mostrar)
        {
            Console.Clear();
            Console.WriteLine("---Menu---");
            Console.WriteLine(". Grupo1");
            Console.WriteLine(". Grupo2");
            Console.WriteLine(". Grupo3");
            Console.WriteLine(". Grupo4");
            Console.WriteLine(". Grupo5");
            Console.WriteLine(". Salida.");
            Console.WriteLine("Escribe el Grupo a escojer: ");
            string opcion = (Console.ReadLine());
            switch (opcion.ToUpper())
            {
                case "GRUPO1":
                    Console.WriteLine("---Grupo1---");
                    Console.WriteLine("1. Ejercicio 1");
                    Console.WriteLine("2. Ejercicio 2");
                    Console.WriteLine("3. Ejercicio 3");
                    Console.WriteLine("4. Ejercicio 4");
                    Console.WriteLine("5. Ejercicio 5");
                    Console.WriteLine("6. Ejercicio 6");
                    int elije = int.Parse(Console.ReadLine());

                    switch (elije)
                    {
                        case 1:
                            Grupo1.horasExtras();
                            break;
                        case 2:
                            Grupo1.Descuento10();
                            break;
                        case 3:
                            Grupo1.DescuentoEje3();
                            break;
                        case 4:
                            Grupo1.segundos();
                            break;
                        case 5:
                            Grupo1.diasHoras();
                            break;
                        case 6:
                            Grupo1.sumadeN();
                            break;

                    }



                    break;

                case "GRUPO2":
                    Console.WriteLine("---Grupo1---");
                    Console.WriteLine("1. Ejercicio 7");
                    Console.WriteLine("2. Ejercicio 8");
                    Console.WriteLine("3. Ejercicio 9");
                    Console.WriteLine("4. Ejercicio 10");
                    Console.WriteLine("5. Ejercicio 11");
                    Console.WriteLine("6. Ejercicio 12");
                    int elije1 = int.Parse(Console.ReadLine());

                    switch (elije1)
                    {
                        case 1:
                            Grupo2.salary();
                            break;
                        case 2:
                            Grupo2.tarifaPago();
                            break;
                        case 3:
                            Grupo2.notas();
                            break;
                        case 4:
                            Grupo2.sumaDigitos();
                            break;
                        case 5:
                            Grupo2.bruto();
                            break;
                        case 6:
                            Grupo2.numeroNaturales();
                            break;
                    }
                    break;

                case "GRUPO3":
                    Console.WriteLine("---Grupo1---");
                    Console.WriteLine("1. Ejercicio 13");
                    Console.WriteLine("2. Ejercicio 14");
                    Console.WriteLine("3. Ejercicio 15");
                    Console.WriteLine("4. Ejercicio 16");
                    Console.WriteLine("5. Ejercicio 17");
                    Console.WriteLine("6. Ejercicio 18");
                    int elije2 = int.Parse(Console.ReadLine());

                    switch (elije2)
                    {
                        case 1:
                            Grupo3.factorial();
                            break;
                        case 2:
                            Grupo3.media();
                            break;
                        case 3:
                            Grupo3.numeroPares();
                            break;
                        case 4:
                            Grupo3.deporte();
                            break;
                        case 5:
                            Grupo3.braulio();
                            break;
                        case 6:
                            Grupo3.primeraVocal();
                            break;
                    }


                    break;

                case "GRUPO4":
                    Console.WriteLine("---Grupo1---");
                    Console.WriteLine("1. Ejercicio 19");
                    Console.WriteLine("2. Ejercicio 20");
                    Console.WriteLine("3. Ejercicio 21");
                    Console.WriteLine("4. Ejercicio 22");
                    Console.WriteLine("5. Ejercicio 23");
                    Console.WriteLine("6. Ejercicio 24");
                    int elije3 = int.Parse(Console.ReadLine());

                    switch (elije3)
                    {
                        case 1:
                            Grupo4.parteFraccionarias();
                            break;
                        case 2:
                            Grupo4.coeficientes();
                            break;
                        case 3:
                            Grupo4.contadores();
                            break;
                        case 4:
                            Grupo4.cubo();
                            break;
                        case 5:
                            Grupo4.Calculadora();
                            break;
                        case 6:
                            Grupo4.area();
                            break;
                    }
                    break;

                case "GRUPO5":
                    Console.WriteLine("---Grupo1---");
                    Console.WriteLine("1. Ejercicio 25");
                    Console.WriteLine("2. Ejercicio 26");
                    Console.WriteLine("3. Ejercicio 27");
                    Console.WriteLine("4. Ejercicio 28");
                    Console.WriteLine("5. Ejercicio 29");
                    Console.WriteLine("6. Ejercicio 30");
                    int elije4 = int.Parse(Console.ReadLine());

                    switch (elije4)
                    {
                        case 1:
                            Grupo5.hipotenusa();
                            break;
                        case 2:
                            Grupo5.circuferencia();
                            break;
                        case 3:
                            Grupo5.retaurat();
                            break;
                        case 4:
                            Grupo5.primerosNumeros();
                            break;
                        case 5:
                            Grupo5.companiaBarner();
                            break;
                        case 6:
                            Grupo5.formulario();
                            break;
                    }
                    break;
                case "SALIR":
                    Console.WriteLine("Saliendo del programa.");
                    mostrar = false;
                    
                    break;
                default:
                    Console.WriteLine("Error. Esta opcion no esta");
                    break;



            }

            if (opcion != "Salir")
            {
                Console.WriteLine("presione Cualquier tecla para volver." );
                Console.ReadKey();
            }
        } 
         
            
    }

}




