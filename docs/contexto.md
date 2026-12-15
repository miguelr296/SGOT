# Contexto vivo del proyecto

## Estado actual
- Semana 1 (sprint 1) · fechas por definir · Objetivo: modelo de dominio en C# (Code First) y diccionario aprobados.
- Tablero configurado y S1-02 cerrada (PR #9). S1-01 pendiente: es la única tarjeta desbloqueada del sprint.
- Q3 y Q8 abiertas; Q9 a medias (`EstadoPago` resuelto como `enum` en D15, falta `IdOrden`). Siguiente decisión libre: D16.
- Antes de modelar las entidades hay que resolver Q3, Q8 y la segunda mitad de Q9 (`docs/decisiones.md`).

## Comandos
- (se agregan cuando existan)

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

## Pendientes que no son de la semana actual
- (ninguno)
