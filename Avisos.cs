interface IObservadorStock
{
    void Notificar(Producto producto);
}

class AvisoCompras : IObservadorStock
{
    public void Notificar(Producto producto)
    {
        Console.WriteLine($"  [Compras] Pedir reposición de {producto.Nombre}: quedan {producto.Stock}");
    }
}

class AvisoRegente : IObservadorStock
{
    public void Notificar(Producto producto)
    {
        Console.WriteLine($"  [Regente] Stock bajo de {producto.Nombre}");
    }
}

class AvisoDuenia : IObservadorStock
{
    public void Notificar(Producto producto)
    {
        Console.WriteLine($"  [Dueña] Stock bajo de {producto.Nombre}: quedan {producto.Stock}");
    }
}
