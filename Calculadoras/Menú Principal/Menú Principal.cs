public class Principal
{
    public static void MenuCalculadora()
    {
        string opcion;
        do
        {
           Console.WriteLine("\n==================MENÚ PRINCIPAL===============");
            Console.WriteLine("1. CALCULADORA BÁSICA");
            Console.WriteLine("2. CALCULADORA CIENTÍFICA");
            Console.WriteLine("3. SALIR");
            Console.WriteLine("===============================================");
            Console.WriteLine("\n¿Qué opción deseas elegir?\n");

            opcion = Utileria.Validacion();

            switch (opcion)
            {
                case "1":
                    Basica.MenuPrincipalBasica();
                    break;

                case "2":
                    Cientifica.MenuCalculadoraCientifica();
                    break;

                case "3":
                    Utileria.Salir();
                    break;

                default:
                    Console.WriteLine("⚠️ Opción no válida. Solo puede ingresar los números que se ecuentran en el menú.");
                    break;
            }
        }while (opcion != "3");
    }
}

