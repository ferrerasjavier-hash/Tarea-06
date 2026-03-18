using System;

// Menú principal
bool ejecutar = true;
while (ejecutar)
{
    Console.WriteLine("\n========== CALCULADORA DE TAREAS ==========");
    Console.WriteLine("1. Calculadora de Edad Exacta");
    Console.WriteLine("2. Corrector de Nombres");
    Console.WriteLine("3. Analizador de Correos");
    Console.WriteLine("4. Salir");
    Console.Write("Selecciona una opción: ");
    
    string opcion = Console.ReadLine();
    
    switch (opcion)
    {
        case "1":
            CalculadoraEdad();
            break;
        case "2":
            CorrectorNombres();
            break;
        case "3":
            AnalizadorCorreos();
            break;
        case "4":
            ejecutar = false;
            Console.WriteLine("¡Hasta luego!");
            break;
        default:
            Console.WriteLine("Opción no válida. Intenta de nuevo.");
            break;
    }
}

// Función 1: Calculadora de Edad Exacta
void CalculadoraEdad()
{
    Console.WriteLine("\n--- Calculadora de Edad Exacta ---");
    Console.Write("Ingresa tu fecha de nacimiento (formato yyyy-MM-dd): ");
    string fechaInput = Console.ReadLine();
    
    try
    {
        DateTime fechaNacimiento = DateTime.Parse(fechaInput);
        TimeSpan diferencia = DateTime.Now - fechaNacimiento;
        int dias = diferencia.Days;
        
        Console.WriteLine($"✓ ¡Tienes {dias} días de vida!");
    }
    catch (FormatException)
    {
        Console.WriteLine("✗ Formato inválido. Por favor usa yyyy-MM-dd (ej: 2005-03-17)");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Error: {ex.Message}");
    }
}

// Función 2: Corrector de Nombres
void CorrectorNombres()
{
    Console.WriteLine("\n--- El Corrector de Nombres ---");
    Console.Write("Ingresa un nombre completo: ");
    string nombre = Console.ReadLine();
    
    if (string.IsNullOrWhiteSpace(nombre))
    {
        Console.WriteLine("✗ Debes ingresar un nombre.");
        return;
    }
    
    // Limpiar: Quitar espacios y convertir a mayúsculas
    string nombreLimpiado = nombre.Trim().ToUpper();
    
    Console.WriteLine($"✓ BIENVENIDO, {nombreLimpiado}");
}

// Función 3: Analizador de Correos
void AnalizadorCorreos()
{
    Console.WriteLine("\n--- Analizador de Correos ---");
    Console.Write("Ingresa un correo electrónico (ej: bartsimpsom@yahoo.com): ");
    string correo = Console.ReadLine();
    
    if (string.IsNullOrWhiteSpace(correo))
    {
        Console.WriteLine("✗ Debes ingresar un correo.");
        return;
    }
    
    // Buscar el símbolo @
    int posicionArroba = correo.IndexOf('@');
    
    if (posicionArroba == -1)
    {
        Console.WriteLine("✗ El correo no contiene el símbolo @");
        return;
    }
    
    // Extraer el dominio (lo que va después del @)
    string dominio = correo.Substring(posicionArroba + 1);
    
    Console.WriteLine($"✓ El dominio es: {dominio}");
}
