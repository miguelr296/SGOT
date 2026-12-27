# AGENTS.md

Proyecto de desarrollo del **SGOT** (Sistema de Gestión de Órdenes y Tiempos) para Clivera Bordados. Un desarrollador. Todo en español salvo el código: documentación, commits, bitácora y términos del dominio en español; el código (proyectos, clases, entidades, pruebas y comentarios) en inglés (D25).

> ⚠️ **El capítulo 5 del informe está obsoleto desde 5.3.1 (D11).** Describe el esquema físico (MER, tablas, diccionario) que ya no se implementa: no se copian de ahí nombres de tablas ni de columnas, y no se cita como respaldo de una regla ni de un diseño. Solo se menciona en `correcciones/Cnn` para documentar **qué dice el informe** frente a la decisión vigente. Los respaldos válidos son las secciones 3.x y 4.x, o una decisión `Dnn`.

## Estado actual

- **Hay código incipiente.** Solución `Clivera.sln` con los cuatro proyectos de D25 y el proyecto de pruebas de D26; entidades de catálogo y núcleo (`Customer`, `Design`, `User`, `Order`, `OrderLine`, `Payment`), financieras y de cierre (`Receivable`, `OperationalClosure`, `OrderStatusHistory`), enums de estado y pago, configuraciones Fluent API y migraciones `InitialCatalog`, `CoreEntities` y `ReceivablesAndClosures`; la prueba de R01 pasa y todavía no hay casos de uso. Documentación en `docs/`, `BITACORA.md` y el informe de origen en `docs/referencia/PROYECTO_SGOT.pdf` (texto en `.txt`). No hay CI ni linter. No inventes comandos.
- Fuente de verdad de lo que se construye: las decisiones del usuario registradas en `docs/decisiones.md` y `docs/plan/`. El informe es referencia histórica: si una decisión lo contradice, no se edita el informe; se documenta en `correcciones/` (formato `Cnn`).
- Plan: 6 semanas, un sprint por semana, 20 HH por semana (120 HH). La semana actual está en `docs/contexto.md`.

## Qué se construye

Aplicación web **local** que reemplaza el cuaderno físico del taller. Cuatro módulos (MVP):
1. **Seguridad y accesos:** login, roles Administrador/Operador, cierre por inactividad.
2. **Gestión comercial:** clientes, diseños (matriz .EMB/.DST) y órdenes con saldo automático.
3. **Monitoreo de producción:** tablero de estados, tiempo estimado con buffer, historial de tiempos.
4. **Caja y liquidación:** pagos, cuentas por cobrar, flujo de caja diario, cierre de orden.

## Restricciones de diseño (no violar)

- **Stack:** C# con ASP.NET Core 8 (Razor Pages, Kestrel), Entity Framework Core y SQL Server Express. Licencias a costo cero.
- **Code First:** el esquema se define en C# (entidades, `DbContext`, configuraciones) y se aplica con migraciones de EF Core. La base no se edita a mano y el esquema del informe 5.3 es solo referencia funcional (D11).
- **Despliegue local:** servidor en la laptop del taller; dispositivos de apoyo por red local (hotspot). Sin nube ni acceso remoto externo.
- **MVP congelado:** no se agregan funciones fuera de los 4 módulos. Lo nuevo va a la bitácora, no al código (informe 3.2 y 4.1.2).
- **Fuera de alcance:** nube, APIs de pago (Yape/Plin), inventario de insumos, integración con la bordadora, SUNAT, digitalización de matrices.
- Formulario de orden: operable solo con teclado para maximizar la velocidad de navegación; sin tope de campos (la toma real de pedido es de 3 a 5 min). Los campos y su orden están en D21.
- Contraseñas con hash (BCrypt), nunca en texto plano. Dinero en `DECIMAL(7,2)`, nunca `float`.
- Todo cobro se guarda en una transacción con rollback. Una orden se cierra solo cuando está Entregada y su saldo es 0 (D12).
- Estados de la orden (En Cola, En Máquina, Terminado, Entregado) y métodos de pago (Efectivo, Transferencia/Yape) son `enum` (D27), no tablas ni texto libre. El estado del dinero va en el `enum PaymentStatus` (D15), no en una tabla catálogo.
- La cola de producción y los tiempos restantes se calculan en memoria; no se guardan.
- Respaldo `.bak` diario automático (`BackgroundService`). Los `.bak` no van al repositorio.
- Pruebas: cada regla de `docs/reglas.md` tiene al menos una prueba. xUnit con `Assert` nativo y dobles escritos a mano (D26).

## Reglas de documentación (obligatorias)

- Cada decisión de diseño va a `docs/decisiones.md` (formato `Dnn`, correlativo: el siguiente es el primero libre). Las dudas sin resolver son `Qn` en la misma página.
- Si una decisión contradice `docs/referencia/`, se crea un archivo `correcciones/Cnn-titulo-corto.md` con la plantilla de `correcciones/README.md`. Los documentos de `docs/referencia/` no se editan.
- Cada regla o control de riesgo va a `docs/reglas.md` con la plantilla (correlativo: siguiente libre) y al menos una prueba.
- Cada sigla o término nuevo va a `docs/glosario.md` en la misma sesión.
- Un capítulo por semana en `docs/capitulos/semana-NN.md` desde `_plantilla.md`, enlazando al tag de la semana.
- Al cerrar una sesión se agrega una entrada arriba en `BITACORA.md` (hice / falló / siguiente paso exacto).
- Si se agrega o mueve un documento, actualiza el índice del `README.md`.

## Flujo de Git

- `main` siempre compila y pasa las pruebas; no se hace merge si fallan.
- Ramas `sN-xx` (una por tarjeta), PR a `main` con `Closes #N`. Sin revisor externo, el PR se revisa con la lista del DoD (`docs/plan/sprints.md` 5.4).
- Commits con prefijo `feat:`, `fix:`, `test:`, `docs:`.
- Tags semanales `semana-01`… `semana-06` y `final`.
- Tablero Kanban en GitHub Projects: Backlog · In progress (WIP 1) · In review (WIP 2) · Done. Tareas de la semana 1 en `docs/plan/kanban.md` sección 7.

## Uso del asistente

- Antes de implementar, confirma si el usuario espera que escribas el código o solo guía y revisión.
- Una tarea por sesión; lo demás se anota en la bitácora. Sigue el orden del plan; si conviene saltarlo, sugiérelo y explica por qué.
- Con mucha información nueva, un concepto a la vez: primero un ejemplo concreto del taller (una orden, un cobro), después el término técnico.

## Mantenimiento del contexto (proactivo, con aprobación)

Nunca edites AGENTS.md, docs/contexto.md ni los anexos de docs/ por iniciativa propia.
Cuando detectes algo que valga la pena recordar, PROPÓNLO al final de tu respuesta.

### Cuándo proponer
- Aparece un comando nuevo (compilar, probar, migrar, correr el servidor, respaldar).
- Cambia la estructura de carpetas o se crea un proyecto/módulo nuevo.
- Se adopta una convención de código (nombres, estilo de pruebas, formato de scripts SQL).
- Se toma una decisión de diseño → `docs/decisiones.md` (siguiente Dnn); si resuelve una Qn, márcala.
- Aparece una sigla o término nuevo → `docs/glosario.md`.
- Se crea o cambia una regla o control de riesgo → `docs/reglas.md`.
- El usuario te corrige algo, o un error se repite → trampa en `docs/contexto.md`.
- Empieza o termina una semana (o el usuario dice "retro", "planning" o "cierre de semana") → ofrece `/retro`.
- Si `docs/contexto.md` tiene más de 60 líneas, o una trampa lleva más de una semana sin ser relevante → propón la poda.
- Sugerencia: además puedes proponer cambios según tu criterio.

### Cómo proponer
Usa exactamente este formato, máximo 2 propuestas por respuesta:

> 📌 **Propuesta de contexto**
> - **Archivo:** docs/contexto.md → sección "Trampas"
> - **Texto:** `<texto exacto a agregar o reemplazar>`
> - **Por qué:** <una frase>
> ¿Lo agrego? (sí / no / editar)

Solo escribe después de un "sí". Si dicen "no", no vuelvas a proponerlo.
No propongas cosas triviales ni lo que ya está documentado.
