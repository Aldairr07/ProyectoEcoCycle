namespace ProyectoEcoCycle.Services;

public static class CalculadoraPuntos
{
    public static int Calcular(string material, double kilos)
    {
        double puntosPorKg = material switch
        {
            "Plástico" => 10,
            "Aluminio" => 20,
            "Papel" => 5,
            "Cartón" => 6,
            "Vidrio" => 8,
            "Electrónico" => 30,
            "Otro" => 3,
            _ => 0
        };

        return (int)Math.Round(kilos * puntosPorKg);
    }
}