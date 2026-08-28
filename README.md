Generador de recibos de préstamo — Especificación y guía (Patrón Builder)

Breve descripción
Este repositorio contiene la especificación SDD requerida por la asignatura y la guía para un ejemplo que demuestra el patrón creacional Builder aplicado a la generación de recibos de préstamo en una biblioteca.

Patrón utilizado
- Builder: permite construir objetos `LoanReceipt` con campos obligatorios y opcionales mediante una API fluent.

Ejecutar el ejemplo (si existe)
- Para ejecutar el ejemplo debe existir un proyecto de consola con la implementación en src/LibraryLoanBuilder. Si el proyecto está presente, ejecutar:

  dotnet run --project src/LibraryLoanBuilder

Si no existe, crear el proyecto en la ruta indicada o actualizar la ruta del proyecto en este README.

Archivos relevantes
- specs/specification.md: especificación SDD con problema, requisitos, patrón seleccionado, diseño propuesto y criterios de aceptación.
- src/: carpeta donde debe ubicarse la implementación de ejemplo (proyecto .NET 8).

Autor: Cesar Bedoya
