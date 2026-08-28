  # Especificación SDD — Ejemplo: Generador de recibos de préstamo (Patrón Builder)

 Autor: Cesar Bedoya

 Propósito

 Documentar el diseño del ejercicio académico que demuestra el uso del patrón creacional Builder para construir objetos complejos (recibos de préstamo) y definir criterios de aceptación medibles antes de implementar el código.

 1. Problema

 Una biblioteca debe generar recibos de préstamo que combinan campos obligatorios (usuario, libro, fecha de préstamo, fecha de devolución) y campos opcionales (recordatorio, política de multas, enlace a eBook, notas). Mantener múltiples constructores o llamadas con parámetros opcionales conduce a código difícil de leer y a errores de inicialización.

 Usuarios:
 - Bibliotecario (interfaz administrativa) que emite el préstamo.
 - Sistema automático que genera y envía el recibo por correo.

 Necesidad:
 - Poder construir instancias de `LoanReceipt` de forma clara, flexible y segura, sin proliferar constructores.

 2. Requisitos (claros y comprobables)

 Funcionales (FR):
 - FR1: El sistema debe permitir crear un recibo mínimo con los campos: Usuario, Libro, FechaPréstamo y FechaDevolución.
 - FR2: El sistema debe permitir añadir opcionalmente: Recordatorio (string), PolíticaDeMultas (string) y EnlaceEbook (URL como string).
 - FR3: La API de construcción debe ser fluent (encadenable) para facilitar la lectura del código cliente.
 - FR4: Deben existir dos ejemplos ejecutables: "Recibo Simple" (solo campos obligatorios) y "Recibo Completo" (obligatorios + todos los opcionales).

 No funcionales (NFR):
 - NFR1: Implementación en C# targeting .NET 8.
 - NFR2: El código debe compilar y ejecutarse desde consola con un comando dotnet (documentado en README.md).
 - NFR3: La implementación debe incluir validaciones mínimas en el builder (campos obligatorios) y reutilización segura del builder.

 3. Patrón seleccionado

 - Patrón: Builder.
 - Justificación: `LoanReceipt` combina parámetros obligatorios y opcionales. Builder permite construir el objeto paso a paso, con una API fluida y validaciones centralizadas. Evita constructores telescópicos y mejora la legibilidad del cliente que construye el recibo.

 4. Diseño propuesto

 Componentes principales:
 - Modelo: `LoanReceipt` (propiedades: User, Book, LoanDate, DueDate, Reminder?, FinePolicy?, EbookLink?).
 - Builder (contrato): `ILoanReceiptBuilder` con métodos encadenables: WithUser(User), WithBook(Book), WithLoanDate(DateTime), WithDueDate(DateTime), WithReminder(string), WithFinePolicy(string), WithEbookLink(string), Build().
 - Implementación: `LoanReceiptBuilder` que mantiene una instancia interna de `LoanReceipt`, aplica valores y valida en Build(). Devolverá el objeto final y reiniciará su estado interno para permitir reuso.
 - Director (opcional): `ReceiptDirector` con métodos auxiliares para crear presets: CreateSimpleReceipt(...) y CreateFullReceipt(...).

 Interacción (flujo):
 - El cliente (ej.: un programa de consola o la UI) usa el builder para establecer campos en cadenas de llamadas y finalmente invoca Build(), o bien llama a ReceiptDirector para obtener presets.

 5. Criterios de aceptación (CA)

 - CA1 (compilación): El proyecto objetivo compila con dotnet build (target .NET 8).
 - CA2 (ejecución): Ejecutando dotnet run --project src/LibraryLoanBuilder (o proyecto equivalente) se imprimen por consola dos recibos: un "Recibo Simple" y un "Recibo Completo".
 - CA3 (validaciones): Al invocar Build() sin alguno de los campos obligatorios se debe lanzar InvalidOperationException con mensaje claro.
 - CA4 (API fluent): Los métodos WithXXX devuelven el builder para permitir encadenamiento; se verificará en ejemplos.
 - CA5 (reutilización): Después de Build(), el builder interno queda reiniciado; construir un segundo recibo con el mismo builder es posible sin contaminación de datos anteriores.

 Ubicación esperada del código

 - Código de ejemplo: src/LibraryLoanBuilder (proyecto de consola .NET 8). Si se usa otro nombre, actualizar README.md con ruta correcta.

 Notas

 - Esta especificación se debe entregar antes de la implementación y servirá como referencia para las pruebas de aceptación.

