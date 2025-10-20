public class Basica
{
    public static void Sumar()
    {
        Console.WriteLine("\n====");
        Console.WriteLine("SUMA");
        Console.WriteLine("====");
        Console.WriteLine("\nIngrese un número: ");
        int numero1 = Utileria.ValidacionEntero();

        Console.WriteLine("Ingrese otro número: ");
        int numero2 = Utileria.ValidacionEntero();

        int resultado = numero1 + numero2;
        Console.WriteLine($"La suma de los números {numero1} y {numero2} es: {resultado}");
    }

    public static void Restar()
    {
        Console.WriteLine("\n====");
        Console.WriteLine("RESTA");
        Console.WriteLine("====");
        Console.WriteLine("\nIngrese un número: ");
        int numero1 = Utileria.ValidacionEntero();

        Console.WriteLine("Ingrese otro número: ");
        int numero2 = Utileria.ValidacionEntero();

        int resultado = numero1 - numero2;
        Console.WriteLine($"La resta de los números {numero1} y {numero2} es: {resultado}");
    }

    public static void Multiplicar()
    {
        Console.WriteLine("\n==============");
        Console.WriteLine("MULTIPLICACIÓN");
        Console.WriteLine("==============");
        Console.WriteLine("\nIngrese un número: ");
        int numero1 = Utileria.ValidacionEntero();

        Console.WriteLine("Ingrese otro número: ");
        int numero2 = Utileria.ValidacionEntero();

        int resultado = numero1 * numero2;
        Console.WriteLine($"El producto de multiplicar los números {numero1} y {numero2} es: {resultado}");
    }

    public static void Dividir()
    {
        Console.WriteLine("\n========");
        Console.WriteLine("DIVISIÓN");
        Console.WriteLine("========");
        Console.WriteLine("\nIngrese un número: ");
        double numero1 = Utileria.ValidacionDouble();

        Console.WriteLine("Ingrese otro número: ");
        double numero2 = Utileria.ExcepcionDivision();

        double resultado = numero1 / numero2;
        Console.WriteLine($"El resultado de dividir {numero1} entre {numero2} es igual a: {resultado}");
    }

    public static void MenuPrincipalBasica()
    {
        string opcion;
        do
        {
            Console.WriteLine("\n==================MENÚ PRINCIPAL===============");
            Console.WriteLine("1. SUMA");
            Console.WriteLine("2. RESTA");
            Console.WriteLine("3. MULTIPLICACIÓN");
            Console.WriteLine("4. DIVISIÓN");
            Console.WriteLine("5. SALIR");
            Console.WriteLine("======================================================\n");
            Console.WriteLine("\n¿Qué opción deseas elegir?\n");
            opcion = Utileria.ValidacionSegunda();

            switch (opcion)
            {
                case "1":
                    Sumar();
                    break;

                case "2":
                    Restar();
                    break;

                case "3":
                    Multiplicar();
                    break;

                case "4":
                    Dividir();
                    break;

                case "5":
                    Utileria.Salir();
                    break;

                default:
                    Console.WriteLine("⚠️ Opción no válida. Solo puede ingresar los números que se ecuentran en el menú.");
                    break;
            }
        } while (opcion != "5");
    }
}