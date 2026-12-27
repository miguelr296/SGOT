# Contexto vivo del proyecto

## Estado actual
- Semana 1 (sprint 1) · 2026-12-14 a 2026-12-21 · Objetivo: modelo de dominio en C# (Code First).
- Tablero en inglés (D14). S1-01 (PR #10), S1-02 (PR #9), S1-03 (PR #11), S1-04 (PR #12), S1-05 (PR #13) y S1-06 (PR #14) cerradas; S1-07 implementada en la rama `s1-07` (migración `Constraints` generada sin aplicar; 1 prueba de dominio y 6 de infraestructura en verde), pendiente de commit, PR y merge.
- Q3, Q8, Q9, Q15 y Q7 resueltas (D23, D21, D24, D22, D26); D25–D32 registradas. Siguiente decisión libre: D33. D25 queda sujeta a revisión al cierre de la semana 4.
- S1-05: `Customer`, `Design`, `User`, `Order`, `OrderLine` y `Payment` (adelantado de S1-06), configuraciones Fluent API, migración `CoreEntities` y prueba de R01; `CommitmentDate` es `DateTime`, `Design.ImagePath` (D28) y el adelanto es un `Payment` (D29).
- S1-06: `Receivable` (Cuenta por cobrar, 1:1 con `Order`, `Status` como `PaymentStatus` en texto; pagado y saldo se calculan desde los pagos), `OperationalClosure` (Cierre operativo, 1:1; `DelayMinutes` = real − estimado y `DeviationPercentage` = retraso ÷ estimado × 100, 2 decimales) y `OrderStatusHistory` (Historial de estados, 1:N; `Status` como `OrderStatus` en texto), con configuraciones Fluent API y migración `ReceivablesAndClosures` generada sin aplicar (se aplica en S2-01).
- S1-07: `CHECK` para enums en texto (D15, D27), rango de `Designs.StitchCount` (R10, D18) y `EstimatedMinutes > 0` (D30); `HasPrecision` en columnas decimales; índice `IX_Orders_Status_CommitmentDate` (R07); migración `Constraints` generada sin aplicar; pruebas de FK/UNIQUE/CHECK y R24 probada en `tests/Clivera.Infrastructure.Tests` con SQLite en memoria (D31, D32). Siguiente: S1-08 (issue #8) tras fusionar S1-07.

## Comandos
- Tablero: `.\scripts\configurar-tablero-s1.ps1` (con `-DryRun` para simular).
- Crear proyecto de biblioteca: `dotnet new classlib -n Clivera.<Layer> -o src/Clivera.<Layer> -f net8.0`.
- Compilar y probar: `dotnet build Clivera.sln` y `dotnet test Clivera.sln`.
- EF Core (en el proyecto de datos): `dotnet ef migrations add <Nombre> --project src/Clivera.Infrastructure --startup-project src/Clivera.Web`; herramienta local `dotnet-ef` en `.config/dotnet-tools.json` (`dotnet tool restore`).

## Convenciones de código
- EF Core Code First: entidades y configuraciones en C#; migraciones versionadas; la base no se edita a mano.
- Si un cambio contradice `docs/referencia/`, se documenta en `correcciones/` y no se edita el informe.
- Solución `Clivera.sln` en la raíz; proyectos en `src/Clivera.<Layer>` (`Domain`, `Application`, `Infrastructure`, `Web`) y pruebas en `tests/Clivera.Domain.Tests` (dominio) y `tests/Clivera.Infrastructure.Tests` (restricciones EF con SQLite en memoria, D31). Arquitectura y puertos en D25; pruebas en D26.
- Código en inglés (identificadores, archivos, nombres de prueba y comentarios); documentación, commits y bitácora en español.

## Trampas y lecciones
Heredadas del proceso del proyecto de referencia; revisar en la primera retro y borrar las que no ocurran.
- Al cerrar una tarjeta, comprobar el contenido de `contexto.md` en `main` después del merge (`git show origin/main:docs/contexto.md`), no solo que exista un commit que diga "actualizar contexto".
- El número de issue no coincide con el ID de la tarjeta (S1-05 puede ser #7): confirmar el número en el tablero antes de escribir `Closes #N`.
- El "siguiente paso exacto" de la última entrada de la bitácora puede quedar obsoleto si el PR se fusiona antes de cerrar la sesión. Contrastar con `git log`; si no coincide, agregar una línea "Corrección (fecha: ...)".
- Cuando una decisión mueve una tarea de semana, actualizar los tres lugares: `sprints.md`, `cronograma.md` y la tabla de `kanban.md`.
- Los enlaces de dependencia se crean en la tarjeta que espera ("Blocked by"). Una tarjeta de cierre no debe bloquear a otras.
- El capítulo 5 del informe (desde 5.3.1) describe un esquema que ya no se implementa (D11, corrección C001). No citarlo como respaldo de una regla ni de un diseño: usar 3.x/4.x o una decisión Dnn. Aviso permanente al inicio de `AGENTS.md`.
- El esquema del informe 5.3 no se copia: los nombres de tablas y columnas salen del código (D11, D25). Si un documento cita una tabla, comprobar que la migración la cree con ese nombre exacto.
- El encabezado de `decisiones.md` ("Siguiente: Dnn") se desincroniza del registro real (llegó a decir D14 con D22 escritas): para saber el siguiente número, mirar el último Dnn del archivo, no el encabezado.
- Las migraciones viven en `Clivera.Infrastructure`; `dotnet ef` se ejecuta con `--project src/Clivera.Infrastructure --startup-project src/Clivera.Web`. Si falta el segundo, falla por no encontrar el `DbContext`.
- Una decisión nueva que cambia una lista (catálogo, estados, arquitectura) debe marcar como sustituidas todas las Dnn anteriores que la afirmaban, no solo la que se recuerda: buscar la palabra clave en `decisiones.md` y `correcciones/` antes de cerrar la sesión.
- Si una entidad se adelanta de una tarjeta a otra (por ejemplo, `Payment` de S1-06 a S1-05), actualizar la tarjeta de origen y la de destino; si no, la tarjeta de origen pide crear algo que ya existe.
- Al probar UNIQUE con EF Core sobre una relación 1:1 sin navegación inversa, agregar un segundo dependiente con el mismo FK marca el primero como `Deleted` en vez de insertar; desligar el primero (`EntityState.Detached`) antes de insertar el duplicado.

## Pendientes que no son de la semana actual
- (ninguno)
