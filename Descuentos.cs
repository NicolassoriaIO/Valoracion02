public interface IEstrategiaDescuento
{
    string Nombre { get; }
    decimal CalcularDescuento(decimal importe);
}

public class DescuentoNormal : IEstrategiaDescuento
{
    public string Nombre => "NORMAL";
    public decimal CalcularDescuento(decimal importe) => 0m;
}

public class DescuentoTerceraEdad : IEstrategiaDescuento
{
    public string Nombre => "TERCERA_EDAD";
    public decimal CalcularDescuento(decimal importe) => importe * 0.20m;
}

public class DescuentoSeguro : IEstrategiaDescuento
{
    public string Nombre => "SEGURO";

    public decimal CalcularDescuento(decimal importe)
    {
        decimal descuento = importe * 0.70m;
        if (descuento > 15m) descuento = 15m;
        return descuento;
    }
}

public class DescuentoEmpleado : IEstrategiaDescuento
{
    public string Nombre => "EMPLEADO";
    public decimal CalcularDescuento(decimal importe) => importe * 0.10m;
}

public class DescuentoConvenio : IEstrategiaDescuento
{

    public string Nombre => "CONVENIO";
    public decimal CalcularDescuento(decimal importe) => importe * 0.15m;

}
