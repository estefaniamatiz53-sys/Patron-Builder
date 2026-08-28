# Módulo de Configuración de Hardware TI - Patrón Builder

## 1. Problema
El departamento de TI necesita un sistema informático para aprovisionar y registrar las configuraciones de diferentes equipos de cómputo corporativos. Las necesidades varían drásticamente según el área: desde equipos básicos de escritorio para recepción hasta potentes estaciones de trabajo para los departamentos de diseño y arquitectura. 

## Patrón Builder Creacional Utilizado
Se implementó el patrón **Builder** para encapsular la construcción del objeto `Computadora`. Permite ensamblar los equipos paso a paso mediante una interfaz fluida, especificando únicamente los componentes necesarios y omitiendo parámetros vacíos.

## Estructura del Repositorio
* `specs/specification.md`: Documento de especificación de diseño de software (SDD).
* `src/`: Código fuente en C# (`Computadora.cs`, `ComputadoraBuilder.cs`, `Program.cs`).
* `README.md`: Resumen del proyecto e instrucciones.

## Instrucciones de Ejecución
1. Abrir una terminal en la carpeta `src/`.
2. Compilar y ejecutar la aplicación con el SDK de .NET:
   `bash`/.
   dotnet run
