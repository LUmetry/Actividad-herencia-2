class Animal
{
    public void Comer()
    {
        Console.WriteLine("El animal está comiendo");
    }

    public void Dormir()
    {
        Console.WriteLine("El animal está durmiendo");
    }
}

class Perro : Animal
{
    public void Ladrar()
    {
        Console.WriteLine("El perro está ladrando");
    }
}
