# Módulo de Configuración de Hardware TI - Patrón Builder

## 1. Problema
El departamento de TI necesita un sistema informático para aprovisionar y registrar las configuraciones de diferentes equipos de cómputo corporativos. Las necesidades varían drásticamente según el área: desde equipos básicos de escritorio para recepción hasta potentes estaciones de trabajo para los departamentos de diseño y arquitectura. 

##  Justificación Patrón Builder Creacional Utilizado
El patrón Builder separa el proceso de construcción de un objeto complejo de su representación final, permitiendo crear distintas configuraciones utilizando el mismo código de ensamblado.

Ventaja frente a la instanciación directa:

Eliminación de null: Permite especificar únicamente las piezas necesarias mediante una interfaz fluida (fluent interface), dejando los componentes opcionales en valores por defecto seguros.

Legibilidad y Orden: El encadenamiento de métodos facilita la lectura y evita depender de la posición exacta de los parámetros en el constructor.

Cumplimiento de SOLID: Aplica el principio Abierto/Cerrado (OCP); si se agregan nuevos componentes de hardware a futuro, no se rompe la firma de la instanciación existente.

## Estructura del Repositorio
* `specs/specification.md`: Documento de especificación de diseño de software (SDD).
* `src/`: Código fuente en C# (`Computadora.cs`, `ComputadoraBuilder.cs`, `Program.cs`).
* `README.md`: Resumen del proyecto e instrucciones.

## Instrucciones de Ejecución
1. Abrir una terminal en la carpeta `src/`.
2. Compilar y ejecutar la aplicación con el SDK de .NET:
   `bash`/.
   dotnet run
