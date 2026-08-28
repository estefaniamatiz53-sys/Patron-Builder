# Software Design Document (SDD) - Módulo de Configuración de Hardware

**Ámbito:** Departamento de Tecnologías de la Información (TI).
**Sistema:** Un módulo de aprovisionamiento corporativo para registrar y configurar el inventario de equipos de cómputo.
**Usuarios:** Coordinadores e ingenieros de soporte TI.

## 1. Problema
El departamento de TI necesita un sistema informático para aprovisionar y registrar las configuraciones de diferentes equipos de cómputo corporativos. Las necesidades varían drásticamente según el área: desde equipos básicos de escritorio para recepción hasta potentes estaciones de trabajo para los departamentos de diseño y arquitectura. 

Actualmente, la instanciación de estos objetos se realiza a través de un constructor "telescópico" que requiere pasar todos los parámetros a la vez, generando código frágil, difícil de mantener y propenso a errores al forzar la introducción de valores `null` o `false`.

## 2. Requisitos
*   **REQ-01:** El sistema debe permitir la configuración de equipos básicos de escritorio requiriendo únicamente la definición de componentes esenciales (procesador y RAM)
*   **REQ-02:** El sistema debe permitir la configuración de estaciones de trabajo admitiendo la especificación de hardware avanzado (gráficas dedicadas, doble monitor, lectores de huellas).
*   **REQ-03:** La sintaxis para ensamblar los equipos debe ser flexible e independiente del orden en que se declaren los componentes.
*   **REQ-04:** El proceso de creación debe omitir por completo la necesidad de pasar valores vacíos (`null`) o negativos explícitos.
*   **REQ-05:** El desarrollo debe implementarse en C# (.NET 9.0) y compilar en Visual Studio Code.

## 3. Patrón Seleccionado
**Patrón Creacional: Builder**
Seleccionado porque permite crear distintas configuraciones y representaciones de un mismo objeto utilizando el mismo proceso de construcción paso a paso, separando la construcción de la representación final.

## 4. Diseño Propuesto
*   **Clase `Computadora` (Producto):** Modelo de datos con propiedades automáticas para el hardware y un método para mostrar especificaciones.
*   **Clase `ComputadoraBuilder` (Constructor):** Encapsula la lógica de ensamblaje mediante métodos con interfaces fluidas que retornan la propia instancia (`this`) para permitir el encadenamiento, Finaliza con un método `.Construir()`.
*   **Cliente:** Archivo principal utilizando Top-level statements de .NET 9.0 para solicitar las construcciones[cite: 2].

## 5. Criterios de Aceptación
*   **CA-01:** Al inicializar un equipo básico, el código no utiliza `null` ni booleanos para omitir piezas.
*   **CA-02:** El código compila correctamente al encadenar al menos tres métodos consecutivos sobre el constructor.
*   **CA-03:** Cumple el principio Abierto/Cerrado; permite añadir nuevos componentes al constructor sin modificar la lógica existente.