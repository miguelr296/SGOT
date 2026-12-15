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
