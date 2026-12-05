using Models;

public class Combo : Producto
{
    public int PlatoPrincipalId { get; set; }
    public int BebidaId { get; set; }
    public int PostreId { get; set; }
    public double Descuento { get; set; } // 0.10 para 10% descuento

    public Combo() { }

    public Combo(string nombre, double precio, int platoPrincipalId, int bebidaId, int postreId, double descuento)
        : base(nombre, precio)
    {
        PlatoPrincipalId = platoPrincipalId;
        BebidaId = bebidaId;
        PostreId = postreId;
        Descuento = descuento;
    }

    public override void MostrarDetalles()
    {
        Console.WriteLine($"Combo: {Nombre}, PlatoPrincipalId: {PlatoPrincipalId}, BebidaId: {BebidaId}, PostreId: {PostreId}, Descuento: {Descuento * 100}%, Precio: {Precio:C}");
    }
}
