namespace DataLab1;

public class Sensor
{
    // Propriétés (Properties) : L'évolution des getters/setters du C++
    // { get; set; } génère automatiquement un champ privé en arrière-plan.
    public int Id { get; set; }
    public string Name { get; set; }
    public string Type { get; set; } // Ex: "Temperature", "Humidity"
    public double Value { get; set; }

    // Constructeur
    public Sensor(int id, string name, string type)
    {
        Id = id;
        Name = name;
        Type = type;
        Value = 0.0; // Valeur par défaut
    }

    // Méthode simple (Similaire à Java/C++)
    public void UpdateValue(double newValue)
    {
        // Validation simple
        if (newValue < -50 || newValue > 100)
        {
            Console.WriteLine($"[ALERTE] Valeur aberrante détectée pour {Name} : {newValue}");
            return;
        }
        Value = newValue;
    }
}
