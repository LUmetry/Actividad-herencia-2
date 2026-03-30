class Persona
{
    public string Nombre;
    public int Edad;

    public Persona(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }

    public void Saludar()
    {
        Console.WriteLine($"Hola, mi nombre es {Nombre} y tengo {Edad} años.");
    }
}

class Estudiante : Persona
{
    public string Carrera;
    public string TiempoEnCarrera;

    public Estudiante(string nombre, int edad, string carrera, string tiempoEnCarrera) : base(nombre, edad)
    {
        Carrera = carrera;
        TiempoEnCarrera = tiempoEnCarrera;
    }

    public void Estudiar()
    {
        Console.WriteLine($"{Nombre} está estudiando {Carrera} y lleva {TiempoEnCarrera} en la carrera.");
    }
}

