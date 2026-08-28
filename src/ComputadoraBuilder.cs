public class ComputadoraBuilder
{
    private Computadora _equipo;

    public ComputadoraBuilder()
    {
        _equipo = new Computadora();
    }

    public ComputadoraBuilder ConProcesador(string cpu)
    {
        _equipo.Procesador = cpu;
        return this;
    }

    public ComputadoraBuilder ConRAM(int gigas)
    {
        _equipo.MemoriaRAM = gigas;
        return this;
    }

    public ComputadoraBuilder ConGraficaDedicada(string gpu)
    {
        _equipo.TarjetaGrafica = gpu;
        return this;
    }

    public ComputadoraBuilder ConDobleMonitor()
    {
        _equipo.TieneDobleMonitor = true;
        return this;
    }

    public ComputadoraBuilder ConLectorHuellas()
    {
        _equipo.TieneLectorHuellas = true;
        return this;
    }

    public Computadora Construir()
    {
        return _equipo;
    }
}