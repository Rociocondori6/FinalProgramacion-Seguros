using ClassLibrary1.Repositories;
using System;
using System.Collections.Generic;
using ClassLibrary1.Models;
using ClassLibrary1.Repositories;
using ClassLibrary1.Data;


GenericRepository<Cliente> clienteRepository = new GenericRepository<Cliente>();
PolizaRepository polizaRepository = new PolizaRepository();
while (true)
{
    Console.WriteLine("Seleccione una opción:");
    Console.WriteLine("1. Alta cliente");
    Console.WriteLine("2. Alta poliza");
    Console.WriteLine("3. Ver polizas con mayor monto asegurado");
    Console.WriteLine("4. Cantidad total de polizas");
    Console.WriteLine("5. Ver polizas ordenadas por números de polizas");
    Console.WriteLine("6. Verificar si existen polizas registradas");
    Console.WriteLine("0. Salir");
    string opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            AltaCliente();
            break;

        case "2":
            AltaPoliza();
            break;

        case "3":
            VerPolizasMayorMontoAsegurado();
            break;

        case "4":
            VerCantidadTotalPolizas();
            break;

        case "5":
            VerPolizasOrdenadasPorNumero();
            break;

        case "6":
            VerificarExistenciaPolizas();
            break;
        case "0":
            Console.WriteLine("Saliendo del programa...");
            return;
        default:
            Console.WriteLine("Opción inválida. Intente nuevamente.");
            break;
    }
}

static void AltaCliente()
{
    Console.WriteLine("Ingrese el DNI del cliente:");
    string dni = Console.ReadLine();
    Console.WriteLine("Ingrese el nombre del cliente:");
    string nombre = Console.ReadLine();
    Cliente nuevoCliente = new Cliente
    {
        Dni = dni,
        Nombre = nombre
    };
    GenericRepository<Cliente> clienteRepository = new GenericRepository<Cliente>();
    clienteRepository.Agregar(nuevoCliente);
    Console.WriteLine("Cliente agregado exitosamente.");
}

static void AltaPoliza()
{
    Console.WriteLine("Ingrese el ID del cliente:");
    int idCliente = int.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese el número de póliza:");
    string numeroPoliza = Console.ReadLine();
    Console.WriteLine("Ingrese el monto asegurado:");
    decimal montoAsegurado = decimal.Parse(Console.ReadLine());
    Poliza nuevaPoliza = new Poliza
    {
        IdCliente = idCliente,
        NumeroPoliza = numeroPoliza,
        MontoAsegurado = montoAsegurado
    };
    GenericRepository<Poliza> polizaRepository = new GenericRepository<Poliza>();
    polizaRepository.Agregar(nuevaPoliza);
    Console.WriteLine("Póliza agregada exitosamente.");
}

static void VerPolizasMayorMontoAsegurado()
{
    var polizaRepository = new PolizaRepository();
    var polizas = polizaRepository.ObtenerMayorMonto(5);
    if (polizas.Count == 0)
    {
        Console.WriteLine("No hay pólizas registradas.");
        return;
    }
}

static void VerCantidadTotalPolizas()
{
    var polizaRepository = new PolizaRepository();
    int cantidad = polizaRepository.ContarPolizas();
    Console.WriteLine($"Cantidad total de pólizas: {cantidad}");
}

static void VerPolizasOrdenadasPorNumero()
{
    var polizaRepository = new PolizaRepository();
    var polizas = polizaRepository.ObtenerOrdenadasPorNumero();
    if (polizas.Count == 0)
    {
        Console.WriteLine("No hay pólizas registradas.");
        return;
    }
}

static void VerificarExistenciaPolizas()
{
    var polizaRepository = new PolizaRepository();
    bool existenPolizas = polizaRepository.ExistenPolizas(0);
    if (existenPolizas)
    {
        Console.WriteLine("Existen pólizas registradas.");
    }
    else
    {
        Console.WriteLine("No existen pólizas registradas.");
    }
}