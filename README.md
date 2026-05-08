# Uso de Genéricos, Delegados y Control de Excepciones en C#

## Descripción general
Esta aplicación de consola fue desarrollada en C# y permite al usuario trabajar con una lista de números de tipo genérico para realizar operaciones matemáticas básicas: suma, resta, multiplicación y división.

El programa fue diseñado para cumplir con los requerimientos de uso de:
- Genéricos
- Delegados
- Control de excepciones

Además, permite trabajar con diferentes tipos de datos numéricos como:
- int
- double
- decimal

## Funcionalidades
- Selección del tipo de dato numérico.
- Agregar números a una lista.
- Mostrar los números almacenados.
- Realizar suma, resta, multiplicación y división de forma secuencial.
- Manejo de errores mediante excepciones.

## Cómo funciona el código

### 1. Uso de Genéricos
Se creó la clase:

`CalculadoraGenerica<T>`

Esta clase usa un tipo genérico `T`, lo que permite reutilizar la misma lógica para diferentes tipos numéricos sin modificar el código.

La lista interna se declara como:

```csharp
private List<T> numeros = new List<T>();