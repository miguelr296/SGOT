# 4. Flujo de trabajo

[← Índice](../../README.md)

## 4.0 Sprints y tablero

El trabajo se organiza en [6 sprints semanales](sprints.md) y se gestiona en el [tablero Kanban](kanban.md). Regla: **1 tarjeta en desarrollo a la vez** (WIP = 1), que coincide con "una tarea por sesión".

## 4.1 Semana tipo (20 HH)

| Bloque | Duración | Qué se hace |
|---|---|---|
| 4 a 5 sesiones de trabajo | ≈ 3–4 h c/u | Tareas de la semana, una por sesión |
| Cierre de semana | ≈ 1 h | Revisar entregable, tag, capítulo semanal (30 min), `/retro` |

## 4.2 Rutina de cada sesión

1. **Retomar (5 min):** `/iniciar` o leer el último "siguiente paso" en la [bitácora](../../BITACORA.md).
2. **Trabajar:** una sola tarea, con un resultado visible (una prueba que pasa, una pantalla que guarda).
3. **Cerrar (10 min):** correr las pruebas, commit, y `/cierre` para la entrada de bitácora (hice / falló / siguiente paso exacto).

## 4.3 Git

- `main` **siempre compila y pasa las pruebas**.
- Una rama por tarjeta: `sN-xx` (ej. `s2-04`).
- PR a `main` con `Closes #N`; sin revisor externo, se revisa con la lista del DoD ([5.4](sprints.md#54-definición-de-terminado-dod)).
- Commits pequeños con prefijo `feat:`, `fix:`, `test:`, `docs:`.
- Al cerrar cada semana: tag `semana-01` … `semana-06`, y `final` al terminar.
- Los scripts SQL de apoyo viven en `db/` y se versionan igual que el código. El esquema no se escribe a mano: se define en C# y se aplica con migraciones de EF Core (`src/`).

## 4.4 Pruebas

- **Cada regla de [reglas.md](../reglas.md) tiene al menos una prueba.**
- Las reglas de dinero (R01, R02, R15) se prueban primero: son las de mayor impacto (F3).
- No se hace merge si las pruebas fallan.
- Framework de pruebas por decidir (Q7).

## 4.5 Documentación

- Un capítulo por semana en `docs/capitulos/`, desde la [plantilla](../capitulos/_plantilla.md); enlaza al tag de la semana.
- Cada decisión → [decisiones](../decisiones.md). Cada regla o control → [reglas](../reglas.md). Cada término nuevo → [glosario](../glosario.md), en la misma sesión.

## 4.6 Uso del asistente

- Por defecto: explica conceptos, revisa código, propone mejoras y detecta errores. Si el usuario quiere que escriba código, lo pide explícitamente.
- Inicio de semana: "empezamos la semana N" → objetivo, tareas y pruebas esperadas.
- Fin de semana: se comparte lo hecho para revisarlo contra el entregable.

## 4.7 Reglas para no descarrilarse

- Una tarea por sesión. Lo demás se anota en la bitácora.
- Primero correcto, luego (si hay tiempo) rápido.
- Trabado más de 30 min → anotar y consultar.
- Nada fuera del MVP: si aparece una idea, va a la bitácora (riesgo F2).

## 4.8 Control de cierre de semana (2 min)

- ¿Entregable cumplido? Sí / Parcial / No.
- HH reales vs. 20 planificadas.
- Si "Parcial" o "No": ¿qué se recorta? (ver [alcance 2.6](alcance.md#26-regla-de-recorte)).
