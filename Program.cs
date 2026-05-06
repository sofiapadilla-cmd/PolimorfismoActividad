using System;

class MetodoPago
{
    public string Titular;

    public MetodoPago(string titular)
    {
        Titular = titular;
    }

    public virtual void ProcesarPago()
    {
        Console.WriteLine($"{Titular} realiza un pago genérico");
    }
}

class Tarjeta : MetodoPago
{
    public Tarjeta(string titular) : base(titular) {}

    public override void ProcesarPago()
    {
        Console.WriteLine($"{Titular} paga con tarjeta");
    }
}

class PayPal : MetodoPago
{
    public PayPal(string titular) : base(titular) {}

    public override void ProcesarPago()
    {
        Console.WriteLine($"{Titular} paga con PayPal");
    }
}

class Program
{
    static void Main()
    {
        MetodoPago p1 = new Tarjeta("Ana");
        MetodoPago p2 = new PayPal("Luis");

        p1.ProcesarPago();
        p2.ProcesarPago();
    }
}