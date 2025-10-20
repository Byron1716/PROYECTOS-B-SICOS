public class Cientifica
{
    public static void Potenciacion()
    {
        Console.WriteLine("\n============");
        Console.WriteLine("POTENCIACIÓN");
        Console.WriteLine("============");
        Console.WriteLine("\nIngrese un número: ");
        int numero1 = Utileria.ValidacionEntero();

        Console.WriteLine("Ingrese otro número: ");
        int numero2 = Utileria.ValidacionEntero();

        int resultado = (int)Math.Pow(numero1, numero2);
        Console.WriteLine($"El resultado de la potencia del número {numero1} elevado a {numero2} es: {resultado}");
    }

    public static void RaizCuadrada()
    {
        Console.WriteLine("\n=============");
        Console.WriteLine("RAÍZ CUADRADA");
        Console.WriteLine("=============");
        Console.WriteLine("\nIngrese un número: ");
        double numero1 = Utileria.Natural();

        double resultado = Math.Sqrt(numero1);
        Console.WriteLine($"La raíz cuadrada del {numero1} es: {resultado}");
    }

    public static void RaizEnesima()
    {
        Console.WriteLine("\n============");
        Console.WriteLine("RAÍZ ENÉSIMA");
        Console.WriteLine("============");
        
        Console.WriteLine("\nIngrese el número que va a usar como índice de la raíz: ");
        double indice = Utileria.ExcepcionDivision();

        Console.WriteLine("Ingrese el número del cual desea obtner la raíz: ");
        double radicando = Utileria.Natural();

 
        double resultado = Math.Pow(radicando, 1.0 / indice);
        Console.WriteLine($"La raíz {indice} del número {radicando} es igual a: {resultado}");
    }

    public static void Logaritmo()
    {
        Console.WriteLine("\n=========");
        Console.WriteLine("LOGARITMO");
        Console.WriteLine("=========");

        Console.WriteLine("\nIngrese el número que va a usar como argumento del logaritmo: ");
        double argumento = Utileria.Natural_2();

        Console.WriteLine("Ingrese el número que desea usar como base: ");
        double basepersonalizada = Utileria.Natural_2();

        double resultado = Math.Log(argumento) / Math.Log(basepersonalizada);
        Console.WriteLine($"El logaritmo en base {basepersonalizada} del número {argumento} es igual a: {resultado}");
    }

    public static void LogaritmoNatural()
    {
        Console.WriteLine("\n=================");
        Console.WriteLine("LOGARITMO NATURAL");
        Console.WriteLine("=================");

        Console.WriteLine("\nIngrese el número que va a usar como argumento del logaritmo: ");
        double argumento = Utileria.Natural_2();

        double resultado = Math.Log(argumento);
        Console.WriteLine($"El logaritmo natural del número {argumento} es igual a: {resultado}");
    }

    public static void Exponencial()
    {
        Console.WriteLine("\n===========");
        Console.WriteLine("EXPONENCIAL");
        Console.WriteLine("===========");

        Console.WriteLine("\nIngrese el número: ");
        double numeroexponencial = Utileria.ValidacionDouble();

        double resultado = Math.Exp(numeroexponencial);
        Console.WriteLine($"El valor de la exponencial elevado al número {numeroexponencial} es igual a: {resultado}");
    }

    public static void Seno()
    {
        Console.WriteLine("\n============");
        Console.WriteLine("FUNCIÓN SENO");
        Console.WriteLine("============");

        Console.WriteLine("\n Ingrese el número del cual quiera obetner el seno");
        double numeroseno = Utileria.ValidacionDouble();

        double resultado = Math.Sin(numeroseno);
        Console.WriteLine("\nResultado en Radianes");
        Console.WriteLine($"El seno de {numeroseno} es igual: {resultado}rad");
    
        Console.WriteLine("\nResultado en Grados");
        Console.WriteLine($"El seno de {numeroseno} es igual a: {resultado*(180/Math.PI)}°");
    }

    public static void Coseno()
    {
        Console.WriteLine("\n==============");
        Console.WriteLine("FUNCIÓN COSENO");
        Console.WriteLine("==============");

        Console.WriteLine("\n Ingrese el número del cual quiera obetner el coseno");
        double numerocoseno = Utileria.ValidacionDouble();

        double resultado = Math.Cos(numerocoseno);
        Console.WriteLine("\nResultado en Radianes");
        Console.WriteLine($"El coseno de {numerocoseno} es igual a: {resultado}rad");
    
        Console.WriteLine("\nResultado en Grados");
        Console.WriteLine($"El coseno de {numerocoseno} es igual a: {resultado*(180/Math.PI)}°");
    }

    public static void Tangente()
    {
        Console.WriteLine("\n================");
        Console.WriteLine("FUNCIÓN TANGENTE");
        Console.WriteLine("================");

        Console.WriteLine("\n Ingrese el número del cual quiera obtener tangente");
        double numerotangente = Utileria.ValidacionDouble();

        double resultado = Math.Tan(numerotangente);
        Console.WriteLine("\nResultado en Radianes");
        Console.WriteLine($"La tangente de {numerotangente} es igual a: {resultado}rad");
    
        Console.WriteLine("\nResultado en Grados");
        Console.WriteLine($"La tangente de {numerotangente} es igual a: {resultado*(180/Math.PI)}°");
    }

    public static void Arcoseno()
    {
        Console.WriteLine("\n================");
        Console.WriteLine("FUNCIÓN ARCOSENO");
        Console.WriteLine("================");

        Console.WriteLine("\nIngrese el número del cual quiera obtner el arcoseno");
        double numeroarcoseno = Utileria.ValidacionArcoseno();

        double resultado = Math.Asin(numeroarcoseno);
        Console.WriteLine("\nResultado en Radianes");
        Console.WriteLine($"El arcoseno de {numeroarcoseno} es igual a: {resultado}rad");

        Console.WriteLine("\nResultado en Grados");
        Console.WriteLine($"El arcoseno de {numeroarcoseno} es igual a: {resultado*(180/Math.PI)}°");
    }

    public static void Arcocoseno()
    {
        Console.WriteLine("\n==================");
        Console.WriteLine("FUNCIÓN ARCOCOSENO");
        Console.WriteLine("==================");

        Console.WriteLine("\nIngrese el número del cual quiera obtner el arcocoseno");
        double numeroarcocoseno = Utileria.ValidacionArcoseno();

        double resultado = Math.Acos(numeroarcocoseno);
        Console.WriteLine("\nResultado en Radianes");
        Console.WriteLine($"El arcocoseno de {numeroarcocoseno} es igual a: {resultado}rad");

        Console.WriteLine("\nResultado en Grados");
        Console.WriteLine($"El arcocoseno de {numeroarcocoseno} es igual a: {resultado*(180/Math.PI)}°");
    }
    
    public static void Arcotangente()
    {
        Console.WriteLine("\n====================");
        Console.WriteLine("FUNCIÓN ARCOTANGENTE");
        Console.WriteLine("====================");

        Console.WriteLine("\nIngrese el número del cual quiera obtner la arcotangente");
        double numeroarcotangente = Utileria.ValidadcionArcotangente();

        double resultado = Math.Atan(numeroarcotangente);
        Console.WriteLine("\nResultado en Radianes");
        Console.WriteLine($"La arcotangente de {numeroarcotangente} es igual a: {resultado}rad");

        Console.WriteLine("\nResultado en Grados");
        Console.WriteLine($"La arcotangente de {numeroarcotangente} es igual a: {resultado*(180/Math.PI)}°");        
    }

    public static void MenuCalculadoraCientifica()
    {
        string opcion;
        do
        {
            Console.WriteLine("\n==================MENÚ PRINCIPAL===============");
            Console.WriteLine("1. POTENCIACIÓN");
            Console.WriteLine("2. RAIZ CUADRADA");
            Console.WriteLine("3. RAIZ ENÉSIMA");
            Console.WriteLine("4. LOGARITMO");
            Console.WriteLine("5. LOGARITMO NATURAL");
            Console.WriteLine("6. EXPONENCIAL");
            Console.WriteLine("7. SENO");
            Console.WriteLine("8. COSENO");
            Console.WriteLine("9. TANGENTE");
            Console.WriteLine("10. ARCOSENO");
            Console.WriteLine("11. ARCOCOSENO");
            Console.WriteLine("12. ARCOTANGENTE");
            Console.WriteLine("13. Salir");
            Console.WriteLine("======================================================\n");
            Console.WriteLine("\n¿Qué opción deseas elegir?\n");
            opcion = Utileria.ValidacionSegunda();

            switch (opcion)
            {
                case "1":
                    Potenciacion();
                    break;

                case "2":
                    RaizCuadrada();
                    break;

                case "3":
                    RaizEnesima();
                    break;

                case "4":
                    Logaritmo();
                    break;

                case "5":
                    LogaritmoNatural();
                    break;

                case "6":
                    Exponencial();
                    break;

                case "7":
                    Seno();
                    break;

                case "8":
                    Coseno();
                    break;

                case "9":
                    Tangente();
                    break;

                case "10":
                    Arcoseno();
                    break;

                case "11":
                    Arcocoseno();
                    break;

                case "12":
                    Arcotangente();
                    break;
                
                case "13":
                    Utileria.Salir();
                    break;

                default:
                    Console.WriteLine("⚠️ Opción no válida. Solo puede ingresar los números que se ecuentran en el menú.");
                    break;
            }
        } while (opcion != "13");
    }
}