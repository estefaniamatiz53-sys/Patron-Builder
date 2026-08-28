using System;

public class Computadora
{
    public string Procesador { get; set; } = string.Empty;
    public int MemoriaRAM { get; set; }
    public string TarjetaGrafica { get; set; } = "Gráficos Integrados";
    public bool TieneDobleMonitor { get; set; }
    public bool TieneLectorHuellas { get; set; }

    public void MostrarEspecificaciones()
    {
        Console.WriteLine($"--- Especificaciones del Equipo ---");
        Console.WriteLine($"CPU: {Procesador} | RAM: {MemoriaRAM}GB | GPU: {TarjetaGrafica}");
        Console.WriteLine($"Doble Monitor: {(TieneDobleMonitor ? "Sí" : "No")} | Lector Huellas: {(TieneLectorHuellas ? "Sí" : "No")}\n");
    }
}
