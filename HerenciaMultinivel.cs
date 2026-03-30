class Dispositivo
{
    public void Encender()
    {
        Console.WriteLine("Dispositivo encendido");
    }
}

class Computadora : Dispositivo
{
    public void EjecutarProgramas()
    {
        Console.WriteLine("Ejecutando programas");
    }
}

class Laptop : Computadora
{
    public void Portabilidad()
    {
        Console.WriteLine("Es fácil de transportar");
    }
}

