# Bitácora de sesiones

[← Índice](README.md)

Una entrada por sesión, la más reciente arriba. Tres líneas bastan.

## Plantilla

```
### AAAA-MM-DD · [ID tarjeta]: [título] · [horas] h
- Hice:
- Falló / dudas:
- Siguiente paso exacto:
```

## Control semanal

| Sem. | Entregable (Sí/Parcial/No) | HH plan | HH reales | ¿Qué se recorta? |
|---|---|---|---|---|
| 1 | | 20 | | |
| 2 | | 20 | | |
| 3 | | 20 | | |
| 4 ⚑ | | 20 | | |
| 5 | | 20 | | |
| 6 ⚑ | | 20 | | |

⚑ = punto de decisión (ver [alcance](docs/plan/alcance.md))

## Sesiones

### 2026-12-26 · S1-07: claves, índices y restricciones en EF Core · 2 h
- Hice: reforcé las configuraciones Fluent API con `CHECK` para los enums en texto (D15, D27), rango de `Designs.StitchCount` (R10, D18) y `EstimatedMinutes > 0` (D30); unifiqué las columnas decimales con `HasPrecision` y agregué el índice `IX_Orders_Status_CommitmentDate` (R07); generé la migración `Constraints` sin aplicarla (se aplica en S2-01); agregué `tests/Clivera.Infrastructure.Tests` con SQLite en memoria (D31) y seis pruebas de modelo, FK huérfana, UNIQUE de `Receivables`/`OperationalClosures` (R24) y `CHECK`; registré D31, D32, glosario, R24 probada y el estado en contexto.
- Falló / dudas: la primera prueba de UNIQUE no fallaba porque EF marca como `Deleted` el dependiente 1:1 ya rastreado al agregar otro con el mismo FK; se desliga el primero antes de insertar el duplicado. Las pruebas: 1 de dominio y 6 de infraestructura en verde.
- Siguiente paso exacto: commitear en `s1-07`, abrir el PR con `Closes #7`, revisar con el DoD y fusionarlo; después verificar `git show origin/main:docs/contexto.md` y empezar S1-08 (issue #8) en `s1-08` con el diccionario del modelo y el capítulo de la semana 1.

### 2026-12-26 · S1-06: entidades financieras y de cierre, migración ReceivablesAndClosures · 3 h
- Hice: creé `Receivable`, `OperationalClosure` y `OrderStatusHistory` con configuraciones Fluent API (1:1 con `Order` para las dos primeras y 1:N para el historial; `OrderId` único en `Receivables` y `OperationalClosures`; enums `PaymentStatus` y `OrderStatus` como texto); `Receivable` calcula lo pagado y el saldo desde los pagos de la orden en vez de duplicar montos (D29); `OperationalClosure` calcula `DelayMinutes` (real − estimado) y `DeviationPercentage` (retraso ÷ estimado × 100, 2 decimales) y rechaza un estimado ≤ 0; registré los `DbSet` en `CliveraDbContext`; generé la migración `ReceivablesAndClosures` sin aplicarla (S2-01); actualicé contexto, glosario y el criterio de S1-06 en kanban.
- Falló / dudas: la última entrada de la bitácora (S1-05) seguía pidiendo commit y PR cuando el PR #13 ya estaba fusionado (`ff41060`); se agregó la línea de corrección. El criterio de S1-06 decía "migración aplicada" y se ajustó: se genera en S1-06 y se aplica en S2-01. La fórmula de `DeviationPercentage` y los campos derivados del cierre se registraron como D30.
- Siguiente paso exacto: commitear en `s1-06`, abrir el PR con `Closes #6`, revisar con el DoD y fusionarlo; después verificar `git show origin/main:docs/contexto.md` y empezar S1-07 (issue #7) en `s1-07` con claves, índices y restricciones en EF Core.
- Corrección (2026-12-26): PR #14 fusionado (`09db73b`); S1-06 cerrada, rama `s1-06` eliminada y tablero sin tarjetas en In progress ni In review. La siguiente tarjeta es S1-07 (issue #7).

### 2026-12-16 · S1-05: entidades núcleo, migración CoreEntities y prueba de R01 · 3 h
- Hice: creé `Customer`, `Design`, `User`, `Order`, `OrderLine` y `Payment` (adelanté `Payment` de S1-06 porque `Order` ya lo necesitaba); configuré las entidades con Fluent API, longitudes, dinero `decimal(7,2)`, medidas `decimal(5,2)` y enums como texto; agregué `Design.ImagePath` (D28); el adelanto pasó a ser el primer `Payment` y el saldo se calcula sumando pagos (D29); generé la migración `CoreEntities`; escribí y pasé `OrderTests.CalculateBalance_WithPartialAdvance_ReturnsRemainingBalance`; actualicé R01, contexto, decisiones, glosario y kanban.
- Falló / dudas: `Order` referenciaba `Payment` antes de que existiera y el build falló con CS0246; se resolvió adelantando `Payment`. `CommitmentDate` pasó de `DateOnly` a `DateTime` porque el acuerdo incluye hora. La migración no se aplicó: queda para S2-01. La cardinalidad mínima de una línea no se impone en la base y se validará en S2-06; es normal crear órdenes sin líneas.
- Siguiente paso exacto: commitear en `s1-05`, abrir el PR con `Closes #5`, revisar con el DoD y fusionarlo; después verificar `git show origin/main:docs/contexto.md` y empezar S1-06 (issue #6) en `s1-06` con `CuentaPorCobrar`, `CierreOperativo` e `HistorialEstadoOrden`.
- Corrección (2026-12-26): PR #13 fusionado (`ff41060`); S1-05 cerrada, rama `s1-05` eliminada y tablero sin tarjetas en In progress ni In review. La siguiente tarjeta es S1-06 (issue #6).

### 2026-12-15 · S1-04: arquitectura hexagonal, D25–D27 y migración inicial · 3 h
- Hice: registré D25 (hexagonal ligera: Domain, Application, Infrastructure, Web y pruebas), D26 (xUnit con `Assert` nativo y dobles a mano) y D27 (`OrderStatus` y `PaymentMethod` como `enum`, con C006); alineé AGENTS.md (código en inglés, aviso del capítulo 5 obsoleto desde 5.3.1 y estado del repo); creé `Clivera.sln` con los cuatro proyectos y las referencias en el sentido de D25, EF Core 8.0.34 y `dotnet-ef` local; escribí `Role`, `GarmentType`, `BusinessParameter`, los tres enums, las configuraciones Fluent API con siembra (2 roles, 5 prendas, 7 parámetros) y la migración `InitialCatalog`; actualicé kanban (S1-04, S1-05), sprints (S2-01, S2-05), glosario, C002/C003 y el índice de correcciones.
- Falló / dudas: el contexto seguía diciendo que faltaba el PR de S1-03 cuando ya estaba fusionado; pasar estados y métodos a `enum` obligó a corregir D12, D13, D15, D16, C002 y C003; había restos de un intento previo con nombres en español (`Clivera.Dominio`, `Clivera.Infraestructura`, `Clivera.Web`, `tests/Clivera.Tests`) que se borraron; los archivos de dominio quedaron con el estilo de la plantilla de Visual Studio (namespace con llaves y cinco `using` sin usar), ya limpiados; `dotnet test` no ejecuta pruebas todavía; los cambios siguen sin commitear.
- Siguiente paso exacto: commitear en `s1-04` lo pendiente (AGENTS, dominio, `Program.cs`, `appsettings.json`, `Data/` y `Migrations/`), abrir el PR con `Closes #4`, revisarlo con el DoD y fusionarlo; después empezar S1-05 con `Customer`, `Design`, `User`, `Order` y `OrderLine`, con `HasConversion<string>()` para `OrderStatus` y la primera prueba de R01.
- Corrección (2026-12-15): PR #12 fusionado (`7d817a3`); S1-04 cerrada, rama `s1-04` eliminada y tablero sin tarjetas en In progress ni In review. La siguiente tarjeta es S1-05 (issue #5).

### 2026-12-15 · Sincronizar documentación tras la fusión de S1-04 · ~0,2 h
- Hice: puse al día `AGENTS.md` (estado del repo con entidades de catálogo y migración `InitialCatalog`), `docs/contexto.md` (S1-04 fusionada en `main`, siguiente S1-05) y anoté la corrección en la entrada de S1-04 de la bitácora; quité de la sección "Trampas" la que decía que no existía `.sln`.
- Falló / dudas: la documentación quedó desfasada tras el merge del PR #12: seguía diciendo que S1-04 estaba en curso y sin PR, y `AGENTS.md` decía que no había entidades ni migración.
- Siguiente paso exacto: empezar S1-05 (issue #5) en rama `s1-05` con `Customer`, `Design`, `User`, `Order` y `OrderLine`, configuración Fluent API, `HasConversion<string>()` para `OrderStatus` y la primera prueba de R01.

### 2026-12-14 · S1-03: Q3 y Q9 resueltas, documentación al día · ~1,5 h
- Hice: puse al día contexto, kanban (S1-03), reglas y glosario; registré D23 (parámetros en tabla `ParametroNegocio`, `Valor` nullable = sin calibrar, 7 claves sembradas) y D24 (`IdOrden` obligatorio y único, Q9 cerrada por obsolescencia de Figura 08/5.3.3–5.3.4); agregué R27 (contraste de tiempo) y R28 (ningún parámetro fijo en el código); reestimé S1-04 (3 HH) y S1-08 (2 HH) y corregí el encabezado de `decisiones.md` (decía D14 con D22 escritas).
- Falló / dudas: el contexto llevaba dos sesiones desfasado y volvió a quedar atrás durante esta misma sesión; Q9 se había anotado como pregunta de diseño cuando su origen ya estaba obsoleto por D11. Todo entra en un solo commit `docs:` de la rama `s1-03`.
- Siguiente paso exacto: abrir el PR de `s1-03` con `Closes #3`, revisarlo con la lista del DoD y fusionarlo; después verificar `git show origin/main:docs/contexto.md` y empezar S1-04 con la entidad `ParametroNegocio` y su siembra.
- Corrección (2026-12-15): PR #11 fusionado (`1d26514`); `s1-03` cerrada y rama `s1-04` creada. La entrada de esta sesión va al cierre.

### 2026-12-14 · D21/D22: formulario con líneas y tiempo estimado · ~1 h
- Hice: registré D21 (encabezado y líneas, precio unitario con descuento aparte, sin tope de campos; sustituye D17) y D22 (estimado manual por orden, cálculo de contraste con umbral asimétrico y 25 % como parámetro); redacté C005; ajusté R01, R04, R05, R06, R10, R11, R12, el glosario, S1-05 en kanban y S2-06/S6-01 en sprints; Q8 y Q15 quedaron resueltas.
- Falló / dudas: cité el MER del capítulo 5 como respaldo sin recordar que desde 5.3 está obsoleto; queda como trampa propuesta. `docs/contexto.md` sigue desactualizado.
- Siguiente paso exacto: revisar C005 y pasar a S1-03 (Q3 y la segunda mitad de Q9 → D23 en adelante).

### 2026-12-14 · S1-01: validar R01–R24 contra el informe · ~1,5 h
- Hice: revisé R01–R24 contra `docs/referencia/PROYECTO_SGOT.txt`; reanclé las 5 reglas que citaban 5.3.x (capítulo 5 obsoleto como esquema por D11); registré las respuestas del taller como D16–D20 y agregué R25 y R26 para los huecos de 3.2.4.
- Falló / dudas: 4.2.3 (máx. 5 campos) chocaba con 4.4.2 y 4.8 D; se resolvió con D17 (el tope cuenta campos tecleados). Queda Q15: la orden sin diseño ponchado no tiene puntadas ni tiempo estimado. No se tocó `docs/referencia/` ni se crearon Cnn.
- Siguiente paso exacto: resolver Q15 y Q3/Q8/Q9 (segunda mitad) en S1-03, en rama `s1-03`, con PR `Closes #3`.

### 2026-12-14 · D15: `EstadoPago` como enum y limpieza de inconsistencias · ~0,5 h
- Hice: registré D15 (`EstadoPago` es `enum`, no tabla catálogo) y alineé D12, `AGENTS.md`, C002, el índice de correcciones, el glosario y la tarjeta S1-04; actualicé `contexto.md` (tablero listo, S1-02 cerrada) y anoté la corrección de la sesión anterior.
- Falló / dudas: `AGENTS.md` decía "siguiente: D14" cuando D14 ya estaba usado; ahora dice D16. Q9 sigue abierta en su segunda mitad (`IdOrden` en `CuentaPorCobrar`).
- Siguiente paso exacto: empezar S1-01 (issue #1) en rama `s1-01`; es la única tarjeta desbloqueada y desbloquea #3.

### 2026-12-14 · S1-02: corregir relaciones de dependencia del tablero · ~1 h
- Hice: cambié la creación de relaciones `blocked by` a GraphQL y añadí comprobación para omitir las existentes; corregí la resolución de IDs GraphQL desde los Issues. Sintaxis, expansión de argumentos y `-DryRun` verificados.
- Falló / dudas: el POST REST devolvió `Invalid request`; el primer intento GraphQL pasó una clave de hashtable en lugar del ID. Confirmé que #3 está bloqueada por #1; las otras seis relaciones siguen pendientes.
- Siguiente paso exacto: ejecutar `.\scripts\configurar-tablero-s1.ps1` otra vez; debe omitir #3←#1 y crear las otras seis. Luego terminar en la interfaz los nombres de columnas y límites WIP.
- Corrección (2026-12-14): tablero terminado y PR #9 fusionado (`f2d6390`); el siguiente paso de arriba quedó cumplido.

### 2026-12-13 · Configuración: decisiones D11–D13 y mecanismo de correcciones · ~1 h
- Hice: registré D11 (Code First), D12 (cuatro estados y `EstadoPago`) y D13 (historial de estados); creé `correcciones/` con C001–C003 y actualicé plan, reglas, glosario, README, AGENTS.md y contexto.
- Falló / dudas: Q3, Q8 y Q9 se dejan para otra sesión (S1-03). Sin repositorio Git aún, la regla de no tocar `docs/referencia/` no se verifica automáticamente.
- Siguiente paso exacto: resolver Q3, Q8 y Q9 en `docs/decisiones.md` y registrarlas como D14, D15 y D16.
- Corrección (2026-12-14): D14 se usó para las columnas del tablero en inglés; Q9 quedó resuelta a medias como D15 (`EstadoPago` es `enum`). Q3 y Q8 siguen abiertas para S1-03, que a su vez espera a S1-01.
