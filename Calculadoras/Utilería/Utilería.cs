public class Utileria
{
    public static int ValidacionEntero()
    {

        int numero;
        string opcion = Console.ReadLine();


        while (string.IsNullOrWhiteSpace(opcion) || !int.TryParse(opcion, out numero))
        {
            if (string.IsNullOrWhiteSpace(opcion))
            {
                Console.WriteLine("⚠️ No puedes dejar esta celda vacía. Intenta nuevamente.");
            }
            else
            {
                Console.WriteLine("⚠️ Este espacio no admite caracteres diferentes que no sean números.");
            }

            Console.Write("Escribe un número: ");
            opcion = Console.ReadLine();
        }

        return numero;
    }

    public static double ExcepcionDivision()
    {
        double numero;
        string opcion = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(opcion) || !double.TryParse(opcion, out numero) || numero == 0)
        {
            if (string.IsNullOrWhiteSpace(opcion))
            {
                Console.WriteLine("⚠️ No puedes dejar esta celda vacía. Intenta nuevamente.");
            }
            else if (!double.TryParse(opcion, out numero))
            {
                Console.WriteLine("⚠️ Este espacio no admite caracteres diferentes que no sean números.");
            }
            else if (numero == 0)
            {
                Console.WriteLine("❌ No se puede dividir entre 0 debido a que eso es una INDEFINICIÓN");
            }

            Console.Write("Escribe otro número: ");
            opcion = Console.ReadLine();
        }
        return numero;
    }


    public static string Validacion()
    {
        string opcion = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(opcion))
        {
            Console.WriteLine("⚠️ No puedes dejar la opción vacía. Intenta nuevamente.");
            Console.Write("Escribe una de las opciones que se encuentran disponibles en el menú: ");
            opcion = Console.ReadLine();
        }
        return opcion;
    }

    public static void Salir()
    {
        Console.WriteLine("👋 Hasta Pronto.");
    }


    public static double ValidacionDouble()
    {
        double numero;
        string opcion = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(opcion) || !double.TryParse(opcion, out numero))
        {
            if (string.IsNullOrWhiteSpace(opcion))
            {
                Console.WriteLine("⚠️ No puedes dejar esta celda vacía. Intenta nuevamente.");
            }
            else
            {
                Console.WriteLine("⚠️ Este espacio no admite caracteres diferentes que no sean números decimales.");
            }

            Console.Write("Escribe un número válido: ");
            opcion = Console.ReadLine();
        }
        return numero;
    }


    public static string ValidacionSegunda()
    {
        string opcion = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(opcion) || !int.TryParse(opcion, out int numero))
        {
            if (string.IsNullOrWhiteSpace(opcion))
            {
                Console.WriteLine("⚠️ No puedes dejar la opción vacía. Intenta nuevamente.");
            }
            else if (!int.TryParse(opcion, out numero))
            {
                Console.WriteLine("⚠️ Solo se permiten números enteros. No ingreses letras ni símbolos.");
            }

            Console.Write("Escribe una opción válida: ");
            opcion = Console.ReadLine();
        }

        return opcion;
    }

    public static double Natural()
    {
        double numero;
        string opcion = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(opcion) || !double.TryParse(opcion, out numero) || numero < 0)
        {
            if (string.IsNullOrWhiteSpace(opcion))
            {
                Console.WriteLine("⚠️ No puedes dejar esta celda vacía. Intenta nuevamente.");
            }
            else if (!double.TryParse(opcion, out numero))
            {
                Console.WriteLine("⚠️ Este espacio no admite caracteres diferentes que no sean números.");
            }
            else if (numero < 0)
            {
                Console.WriteLine("❌ Se debe poner un número mayor que 0, debido a que no existe la raíz cuadrada de un número negativo en el campo de los números reales");
            }

            Console.Write("Escribe otro número: ");
            opcion = Console.ReadLine();
        }
        return numero;
    }

    public static double Natural_2()
    {
        double numero;
        string opcion = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(opcion) || !double.TryParse(opcion, out numero) || numero < 1)
        {
            if (string.IsNullOrWhiteSpace(opcion))
            {
                Console.WriteLine("⚠️ No puedes dejar esta celda vacía. Intenta nuevamente.");
            }
            else if (!double.TryParse(opcion, out numero))
            {
                Console.WriteLine("⚠️ Este espacio no admite caracteres diferentes que no sean números.");
            }
            else if (numero < 1)
            {
                Console.WriteLine("❌ Se debe poner un número mayor que 1");
            }

            Console.Write("Escribe un número válido: ");
            opcion = Console.ReadLine();
        }
        return numero;
    }

    public static double ValidacionArcoseno()
    {
        double numero;
        string opcion = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(opcion) || !double.TryParse(opcion, out numero) || numero > 1 || numero < -1)
        {
            if (string.IsNullOrWhiteSpace(opcion))
            {
                Console.WriteLine("⚠️ No puedes dejar esta celda vacía. Intenta nuevamente.");
            }
            else if (!double.TryParse(opcion, out numero))
            {
                Console.WriteLine("⚠️ Este espacio no admite caracteres diferentes que no sean números decimales.");
            }
            else if (numero > 1 || numero < -1)
            {
                Console.WriteLine("Lo sentimos el rango para obtner el arcossno debe estar entre 1 y -1");
            }
            else if (numero < -1)
            {
                Console.WriteLine("Lo sentimos el rango para obtner el arcossno debe estar entre 1 y -1");
            }

            Console.Write("Escribe un número válido: ");
            opcion = Console.ReadLine();
        }
        return numero;
    }

    public static double ValidadcionArcotangente()
    {
        double numero;
        string opcion = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(opcion) || !double.TryParse(opcion, out numero))
        {
            if (string.IsNullOrWhiteSpace(opcion))
            {
                Console.WriteLine("⚠️ No puedes dejar esta celda vacía. Intenta nuevamente.");
            }
            else
            {
                Console.WriteLine("⚠️ Este espacio no admite caracteres diferentes que no sean números.");
            }

            Console.Write("Escribe un número válido: ");
            opcion = Console.ReadLine();
        }
        return numero;
    }
    
}