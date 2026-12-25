Console.WriteLine("Hello, World!");

var superman = new SuperHeroe();
 superman.Id = 1;
 superman.Nombre = "Superman";
 superman.IdentidadSecreta = "Clark Kent";
 superman.Ciudad = "Metropolis";
 superman.PuedeVolar = true;
 superman.SuperPoderes = new[]{"Vision Rayos X","Volar", "Super Fuerza", "Ojos Rayos lazer"};

var spiderman = new SuperHeroe();

 spiderman.Id = 2;
 spiderman.Nombre = "Spiderman";
 spiderman.IdentidadSecreta = "Peter Parker";
 spiderman.Ciudad = "Nueva York";
 spiderman.PuedeVolar = false;
 spiderman.SuperPoderes = new[]{"Super Fuerza","Telaranias", "Sentido aracnido"};


class SuperHeroe{
    public int Id;
    public string Nombre;
    public string IdentidadSecreta;
    public string Ciudad;
    public string[] SuperPoderes;
    public bool PuedeVolar;
}