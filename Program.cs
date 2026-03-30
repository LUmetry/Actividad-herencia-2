//herencia basica
Estudiante Estudiante1 = new Estudiante("Joerlyn", 20, "Derecho", "3 años");
Estudiante1.Saludar();
Estudiante1.Estudiar();

//herencia sobreescritura
Carro carro1 = new Carro();
carro1.Arrancar();

//herencia multiple
Perro perro1 = new Perro();
perro1.Comer();
perro1.Dormir();
perro1.Ladrar();

//herencia jerarquica
Gerente gerente1 = new Gerente();
gerente1.Trabajar();
gerente1.Dirigir();

Programador programador1 = new Programador();
programador1.Trabajar();
programador1.Programar();

//herencia multinivel
Laptop laptop1 = new Laptop();
laptop1.Encender();
laptop1.EjecutarProgramas();
laptop1.Portabilidad();