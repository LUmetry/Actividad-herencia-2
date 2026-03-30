class Vehiculo
{
    public virtual void Arrancar()
    {
        Console.WriteLine("El vehículo está arrancando");
    }
}

class Carro : Vehiculo
{
    public override void Arrancar()
    {
        Console.WriteLine("El carro arranca con llave o botón");
    }
}



