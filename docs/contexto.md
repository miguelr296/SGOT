# Contexto vivo del proyecto

## Estado actual
- Semana 1 (sprint 1) · fechas por definir · Objetivo: modelo de dominio en C# (Code First).
- Tablero en inglés (D14) y S1-01 cerrada (PR #10). Sin tarjetas en curso; S1-03 es la única desbloqueada.
- Q3 y Q9 resueltas como D23 (tabla `ParametroNegocio`) y D24 (`IdOrden` 1:1); Q8 y Q15 ya estaban cerradas. Siguiente decisión libre: D25.
- S1-03 lista para cerrar: falta el commit y el PR `Closes #3`. La documentación quedó al día el 2026-12-14.

## Comandos
- Tablero: `.\scripts\configurar-tablero-s1.ps1` (con `-DryRun` para simular).

## Convenciones de código
- EF Core Code First: entidades y configuraciones en C#; migraciones versionadas; la base no se edita a mano.
- Si un cambio contradice `docs/referencia/`, se documenta en `correcciones/` y no se edita el informe.

## Trampas y lecciones
Heredadas del proceso del proyecto de referencia; revisar en la primera retro y borrar las que no ocurran.
- Al cerrar una tarjeta, comprobar el contenido de `contexto.md` en `main` después del merge (`git show origin/main:docs/contexto.md`), no solo que exista un commit que diga "actualizar contexto".
- El número de issue no coincide con el ID de la tarjeta (S1-05 puede ser #7): confirmar el número en el tablero antes de escribir `Closes #N`.
- El "siguiente paso exacto" de la última entrada de la bitácora puede quedar obsoleto si el PR se fusiona antes de cerrar la sesión. Contrastar con `git log`; si no coincide, agregar una línea "Corrección (fecha: ...)".
- Cuando una decisión mueve una tarea de semana, actualizar los tres lugares: `sprints.md`, `cronograma.md` y la tabla de `kanban.md`.
- Los enlaces de dependencia se crean en la tarjeta que espera ("Blocked by"). Una tarjeta de cierre no debe bloquear a otras.
- El capítulo 5 del informe (desde 5.3.1) describe un esquema que ya no se implementa (D11). No citarlo como respaldo de una regla ni de un diseño: usar 3.x/4.x o una decisión Dnn. La corrección Cnn que formaliza la obsolescencia está pendiente.
- El encabezado de `decisiones.md` ("Siguiente: Dnn") se desincroniza del registro real (llegó a decir D14 con D22 escritas): para saber el siguiente número, mirar el último Dnn del archivo, no el encabezado.

## Pendientes que no son de la semana actual
- (ninguno)
