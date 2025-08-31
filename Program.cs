using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static Dictionary<string, string> diccionarioInglesEspañol = new Dictionary<string, string>();
    static Dictionary<string, string> diccionarioEspañolIngles = new Dictionary<string, string>();

    static void Main(string[] args)
    {
        InicializarDiccionario();
        MostrarMenu();
    }

    static void InicializarDiccionario()
    {
        // Palabras base en inglés -> español
        var palabrasBase = new Dictionary<string, string>
        {
            {"time", "tiempo"},
            {"person", "persona"},
            {"year", "año"},
            {"way", "camino/forma"},
            {"day", "día"},
            {"thing", "cosa"},
            {"man", "hombre"},
            {"world", "mundo"},
            {"life", "vida"},
            {"hand", "mano"},
            {"part", "parte"},
            {"child", "niño/a"},
            {"eye", "ojo"},
            {"woman", "mujer"},
            {"place", "lugar"},
            {"work", "trabajo"},
            {"week", "semana"},
            {"case", "caso"},
            {"point", "punto/tema"},
            {"government", "gobierno"},
            {"company", "empresa/compañía"}
        };

        foreach (var palabra in palabrasBase)
        {
            AgregarPalabraDiccionario(palabra.Key, palabra.Value);
        }
    }

    static void AgregarPalabraDiccionario(string palabraIngles, string palabraEspanol)
    {
        // Agregar al diccionario inglés-español
        diccionarioInglesEspañol[palabraIngles.ToLower()] = palabraEspanol.ToLower();
        
        // Agregar al diccionario español-inglés
        diccionarioEspañolIngles[palabraEspanol.ToLower()] = palabraIngles.ToLower();
    }

    static void MostrarMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("==================== MENÚ ====================");
            Console.WriteLine("1. Traducir una frase");
            Console.WriteLine("2. Agregar palabras al diccionario");
            Console.WriteLine("0. Salir");
            Console.WriteLine("==============================================");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    TraducirFrase();
                    break;
                case "2":
                    AgregarPalabra();
                    break;
                case "0":
                    Console.WriteLine("¡Gracias por usar el traductor!");
                    return;
                default:
                    Console.WriteLine("Opción no válida. Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void TraducirFrase()
    {
        Console.Clear();
        Console.WriteLine("=== TRADUCIR FRASE ===");
        Console.Write("Ingrese la frase a traducir: ");
        string frase = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(frase))
        {
            Console.WriteLine("No se ingresó ninguna frase.");
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadKey();
            return;
        }

        // Determinar el idioma de origen
        bool esIngles = EsFraseIngles(frase);
        string[] palabras = frase.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        List<string> palabrasTraducidas = new List<string>();

        foreach (string palabra in palabras)
        {
            string palabraLimpia = LimpiarPalabra(palabra);
            string traduccion = TraducirPalabra(palabraLimpia, esIngles);
            
            if (traduccion != palabraLimpia)
            {
                // Mantener el formato original (mayúsculas/minúsculas)
                string palabraTraducida = MantenerFormato(palabra, traduccion);
                palabrasTraducidas.Add(palabraTraducida);
            }
            else
            {
                palabrasTraducidas.Add(palabra);
            }
        }

        string fraseTraducida = string.Join(" ", palabrasTraducidas);
        
        Console.WriteLine("\nFrase original: " + frase);
        Console.WriteLine("Traducción: " + fraseTraducida);
        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }

    static string TraducirPalabra(string palabra, bool esIngles)
    {
        string palabraLower = palabra.ToLower();
        
        if (esIngles)
        {
            if (diccionarioInglesEspañol.ContainsKey(palabraLower))
                return diccionarioInglesEspañol[palabraLower];
        }
        else
        {
            if (diccionarioEspañolIngles.ContainsKey(palabraLower))
                return diccionarioEspañolIngles[palabraLower];
        }

        return palabra; // Si no encuentra traducción, devuelve la misma palabra
    }

    static bool EsFraseIngles(string frase)
    {
        // Contar palabras que existen en cada diccionario
        string[] palabras = frase.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        
        int contadorIngles = 0;
        int contadorEspanol = 0;

        foreach (string palabra in palabras)
        {
            string palabraLimpia = LimpiarPalabra(palabra).ToLower();
            
            if (diccionarioInglesEspañol.ContainsKey(palabraLimpia))
                contadorIngles++;
            
            if (diccionarioEspañolIngles.ContainsKey(palabraLimpia))
                contadorEspanol++;
        }

        // Si hay más palabras en inglés que en español, asumimos que es inglés
        return contadorIngles >= contadorEspanol;
    }

    static string LimpiarPalabra(string palabra)
    {
        // Remover signos de puntuación al final de la palabra
        char[] signosPuntuacion = { '.', ',', ';', ':', '!', '?', '"', '\'' };
        return palabra.TrimEnd(signosPuntuacion);
    }

    static string MantenerFormato(string palabraOriginal, string traduccion)
    {
        // Mantener mayúsculas/minúsculas del formato original
        if (char.IsUpper(palabraOriginal[0]))
        {
            if (traduccion.Length > 0)
            {
                return char.ToUpper(traduccion[0]) + traduccion.Substring(1);
            }
        }
        return traduccion;
    }

    static void AgregarPalabra()
    {
        Console.Clear();
        Console.WriteLine("=== AGREGAR PALABRA AL DICCIONARIO ===");
        
        Console.Write("Ingrese la palabra en inglés: ");
        string palabraIngles = Console.ReadLine().Trim();
        
        Console.Write("Ingrese la traducción en español: ");
        string palabraEspanol = Console.ReadLine().Trim();

        if (string.IsNullOrWhiteSpace(palabraIngles) || string.IsNullOrWhiteSpace(palabraEspanol))
        {
            Console.WriteLine("Error: Ambas palabras deben tener contenido.");
        }
        else
        {
            AgregarPalabraDiccionario(palabraIngles, palabraEspanol);
            Console.WriteLine($"Palabra agregada: {palabraIngles} -> {palabraEspanol}");
        }

        Console.WriteLine("Presione cualquier tecla para continuar...");
        Console.ReadKey();
    }
}