using System;

Console.WriteLine("Configurando Inventario de TI...\n");

Computadora pcRecepcion = new ComputadoraBuilder()
    .ConProcesador("Intel Core i3")
    .ConRAM(8)
    .Construir();

pcRecepcion.MostrarEspecificaciones();

Computadora pcDiseno = new ComputadoraBuilder()
    .ConProcesador("Intel Xeon W")
    .ConRAM(64)
    .ConGraficaDedicada("NVIDIA RTX A4000")
    .ConDobleMonitor()
    .ConLectorHuellas()
    .Construir();

pcDiseno.MostrarEspecificaciones();