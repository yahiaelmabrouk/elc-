using DataLab1;

// Création d'une liste de capteurs
List<Sensor> fleet = new List<Sensor>();

// Ajout dynamique
fleet.Add(new Sensor(1, "Sonde_Nord", "Temp"));
fleet.Add(new Sensor(2, "Sonde_Sud", "Temp"));
fleet.Add(new Sensor(3, "Sonde_Ext", "Co2"));

// Simulation de données aléatoires
Random rnd = new Random();

Console.WriteLine($"\nTraitement de {fleet.Count} capteurs ... ");

// Boucle foreach (Standard moderne)
foreach (var sensor in fleet)
{
    // Génération d'une valeur aléatoire entre 10 et 40
    double randomVal = rnd.Next(100, 400) / 10.0;

    sensor.UpdateValue(randomVal);

    // Affichage formaté
    // \t = tabulation
    Console.WriteLine($"→ ID: {sensor.Id}\t Nom: {sensor.Name}\t Val: {sensor.Value}");
}
