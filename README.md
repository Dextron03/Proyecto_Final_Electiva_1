# Proyecto de Análisis de Clientes

Este proyecto es una aplicación de consola .NET diseñada para **leer y procesar datos de clientes desde archivos CSV**. El objetivo principal es analizar la información de diversas fuentes para obtener insights sobre los clientes, productos y sus comentarios.

---

## Diagrama Entidad-Relación

A continuación se muestra el **modelo entidad-relación (ERD)** del proyecto:

<p align="center">
  <img src="./Diagrama sin título.drawio.png" alt="Diagrama ERD" width="800"/>
</p>

## Estructura del Proyecto

* `AnalisisCliente.sln`: Solución principal de Visual Studio que agrupa todos los proyectos.
* `LectorCsv/`: Proyecto principal de la aplicación de consola.

  * `Models/`: Clases que representan los datos (ej. `Cliente`, `Producto`, `Encuesta`).
  * `Repositories/`: Capa de acceso a datos, responsable de leer directamente los archivos CSV.
  * `Services/`: Contiene la lógica de negocio para orquestar la lectura y procesamiento de los datos.
  * `csv/`: Directorio donde se deben ubicar los archivos CSV de entrada.

---

## Flujo de Datos

1. La aplicación se inicia y se instancia el `CsvService`.
2. El `CsvService` llama al `CsvRepository` para acceder a los archivos CSV.
3. El `CsvRepository` lee los archivos `.csv` ubicados en la carpeta `LectorCsv/csv/`.
4. Cada fila de los CSV es **mapeada a un modelo de datos** correspondiente (`Cliente`, `Producto`, `Encuesta`, etc.).
5. Los datos cargados en memoria son procesados por el `CsvService`, realizando análisis, filtrados o validaciones según la lógica definida.
6. Finalmente, los resultados del análisis pueden ser mostrados en consola o guardados en archivos de salida.

---

## Estado de la Carga de Datos

Actualmente, **no se pudo implementar la carga de datos directamente a la base de datos** debido a errores y restricciones presentados por Entity Framework Core (EF Core).

Por el momento, se cuenta con un **lector de CSV funcional** que utiliza **métodos y clases genéricas** para leer cualquier archivo CSV y mapearlo a los modelos correspondientes en memoria. Esto permite seguir con el análisis de datos sin depender de la base de datos, dejando la integración con EF Core como un paso pendiente.

---

## Cómo Ejecutar

Desde la raíz del proyecto, ejecuta:

```sh
dotnet run --project "LectorCsv/LectorCsv.csproj"
```

Esto iniciará la lectura de los CSV y el procesamiento de los datos en memoria según la lógica definida.

---

