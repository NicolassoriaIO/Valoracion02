# Farmacia San Roque — Valoración 02 (Caso 1)

**Trabajo académico de evaluación — Valoración 02, Caso 1.**
Universidad Privada Domingo Savio · Programación IV.

> Este repositorio corresponde a una actividad académica y de evaluación individual.
> Su contenido (código, hoja de respuestas, capturas y documentación) fue desarrollado como
> parte de la Valoración 02 y se publica únicamente como evidencia de entrega. No está pensado
> para uso comercial.

## Consigna

**Reorganizar un programa con patrones de diseño.** El programa de partida registra las ventas
del mostrador de una farmacia: calcula el descuento según el tipo de cliente, descuenta el stock
y avisa cuando un producto llega a su mínimo. Funciona, pero tiene dos problemas de diseño que
dificultan el cambio.

## Problemas de diseño identificados

| # | Dónde está | Síntoma | Patrón aplicado |
|---|---|---|---|
| 1 | `Farmacia.Vender`: cadena `if / else if` sobre `tipoCliente` | Cada tipo de cliente nuevo obliga a modificar `Vender`; mezcla la política de descuento con la venta | **Strategy** (`IEstrategiaDescuento` y una estrategia por tipo de cliente) |
| 2 | `Farmacia.Vender`: bloque `if (p.Stock <= p.Minimo)` que imprime `[Compras]` y `[Regente]` | Agregar un aviso nuevo obliga a modificar `Farmacia`; está acoplada a cada destinatario | **Observer** (`IObservadorStock` y observadores `Compras`, `Regente`, `Dueña`) |

## Estructura del proyecto

```
Caso1.csproj
Program.cs      -> punto de entrada, clase Producto y clase Farmacia
Descuentos.cs   -> IEstrategiaDescuento + estrategias de descuento por tipo de cliente
Avisos.cs       -> IObservadorStock + observadores de stock bajo
```

- `Farmacia` mantiene la lista de productos y una lista de observadores (`RegistrarObservador`).
- `Vender` recibe una `IEstrategiaDescuento` y, cuando el stock queda en el mínimo o menos,
  notifica a todos los observadores registrados.
- `Program.cs` arma los objetos: registra los observadores y llama a `Vender` con la estrategia
  correspondiente.

## Cómo ejecutarlo

Requisito: .NET SDK 10.

```powershell
dotnet run
```

Salida original (debe ser idéntica después de reorganizar):

```text
Venta: 20 x Paracetamol 500 mg (NORMAL) = Bs 30.00
Venta: 10 x Amoxicilina 500 mg (TERCERA_EDAD) = Bs 24.00
  [Compras] Pedir reposición de Amoxicilina 500 mg: quedan 2
  [Regente] Stock bajo de Amoxicilina 500 mg
Venta: 8 x Paracetamol 500 mg (SEGURO) = Bs 3.60
  [Compras] Pedir reposición de Paracetamol 500 mg: quedan 2
  [Regente] Stock bajo de Paracetamol 500 mg
Venta: 5 x Ibuprofeno 400 mg (EMPLEADO) = Bs 9.00
```

## Cambios que soporta la solución

1. **Tipo de cliente `CONVENIO` (15 % de descuento):** se agrega `DescuentoConvenio` sin
   modificar el método `Vender`.
2. **Tercer aviso de stock bajo `[Dueña]`:** se agrega `AvisoDuenia` y se registra como
   observador sin modificar la clase `Farmacia`.

## Entregables

- Hoja de respuestas física, con nombre y firma, entregada al docente.
- Repositorio público en GitHub con el código de partida en el primer commit y la solución en
  los siguientes.
- PDF en formato APA 7 (`nombre.apellido.pdf`) con el código antes y después, la captura de
  ejecución (salida original y los dos cambios), el diagrama de clases y el enlace al repositorio.
