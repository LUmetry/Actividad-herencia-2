class Empleado
{
    public void Trabajar()
    {
        Console.WriteLine("El empleado está trabajando");
    }
}

class Gerente : Empleado
{
    public void Dirigir()
    {
        Console.WriteLine("El gerente está dirigiendo");
    }
}

class Programador : Empleado
{
    public void Programar()
    {
        Console.WriteLine("El programador está escribiendo código");
    }
}