// Valoración 02 - Caso 1: Farmacia San Roque (venta en mostrador)
// El programa funciona. El problema es lo que cuesta cambiarlo.
using System;
using System.Collections.Generic;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var farmacia = new Farmacia();
farmacia.RegistrarObservador(new AvisoCompras());
farmacia.RegistrarObservador(new AvisoRegente());
farmacia.RegistrarObservador(new AvisoDuenia());
farmacia.Vender("Paracetamol 500 mg", 20, new DescuentoNormal());
farmacia.Vender("Amoxicilina 500 mg", 10, new DescuentoTerceraEdad());
farmacia.Vender("Paracetamol 500 mg", 8, new DescuentoSeguro());
farmacia.Vender("Ibuprofeno 400 mg", 5, new DescuentoEmpleado());
farmacia.Vender("Ibuprofeno 400 mg", 5, new DescuentoConvenio());

class Producto
{
    public string Nombre = "";
    public decimal Precio;
    public int Stock;
    public int Minimo;
}

class Farmacia
{
    private readonly List<Producto> productos = new List<Producto>
    {
        new Producto { Nombre = "Paracetamol 500 mg", Precio = 1.50m, Stock = 30, Minimo = 5 },
        new Producto { Nombre = "Amoxicilina 500 mg", Precio = 3.00m, Stock = 12, Minimo = 5 },
        new Producto { Nombre = "Ibuprofeno 400 mg", Precio = 2.00m, Stock = 40, Minimo = 10 },
    };

    private readonly List<IObservadorStock> observadores = new List<IObservadorStock>();

    public void RegistrarObservador(IObservadorStock observador)
    {
        observadores.Add(observador);
    }

    public void Vender(string nombre, int cantidad, IEstrategiaDescuento descuento)
    {
        Producto p = productos.Find(x => x.Nombre == nombre)!;
        decimal importe = p.Precio * cantidad;

        decimal total = importe - descuento.CalcularDescuento(importe);
        p.Stock -= cantidad;
        Console.WriteLine($"Venta: {cantidad} x {nombre} ({descuento.Nombre}) = Bs {total:0.00}");

        if (p.Stock <= p.Minimo)
        {
            foreach (var observador in observadores)
            {
                observador.Notificar(p);
            }
        }
    }
}
