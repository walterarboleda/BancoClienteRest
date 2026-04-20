using System.Net.Http.Json;
using System;



using var client = new HttpClient();
// Cambia el puerto por el que asigne Visual Studio al ejecutar la API
client.BaseAddress = new Uri("https://localhost:7029/");

Console.WriteLine("--- CONSULTA DE SALDO BANCO (REST) ---"); // 

// Captura de datos 
Console.Write("Número de Cuenta: ");
string nro = Console.ReadLine();
Console.Write("Tipo (Ahorros/Corriente): ");
string tipo = Console.ReadLine();
Console.Write("Monto de la compra: ");
decimal monto = decimal.Parse(Console.ReadLine());

try
{
    // Llamada al endpoint REST
    string url = $"verificar-saldo?numeroCuenta={nro}&tipoCuenta={tipo}&montoCompra={monto}";
    var respuesta = await client.GetFromJsonAsync<ResultadoBanco>(url);

    if (respuesta != null && respuesta.autorizado) 
    {
        Console.WriteLine("RESULTADO: Compra Autorizada."); 
    }
    else
    {
        Console.WriteLine("RESULTADO: Fondos insuficientes o datos erróneos."); 
    }
}
catch (Exception ex)
{
    Console.WriteLine("Error de conexión: " + ex.Message); 
}

Console.WriteLine("Presione Enter para salir...");
Console.ReadLine();

// Clase auxiliar para deserializar el JSON
public record ResultadoBanco(bool autorizado);
