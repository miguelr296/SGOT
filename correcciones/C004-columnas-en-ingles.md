# C004 — Columnas del tablero en inglés

- **Fecha:** 2026-12-14
- **Decisión:** [D14](../docs/decisiones.md)
- **Estado:** Aprobada

## Qué dice el informe

La sección 5.1 define el tablero con cuatro estados: Por Hacer, En Desarrollo, En Pruebas y Finalizado.

## Qué se decide

El tablero usa los nombres por defecto de GitHub Projects: **Backlog, In progress, In review y Done**. Se elimina la opción `Ready` que trae la plantilla. Se mantienen cuatro columnas y los límites WIP: In progress = 1, In review = 2.

## Por qué

El tablero se creó con la plantilla de GitHub y los nombres en inglés evitan renombrar opciones y automatizaciones. Los cuatro estados y su orden no cambian; solo cambia la etiqueta visible.

## Dónde impacta

- `docs/plan/kanban.md` 6.2 (columnas) y 6.2.1 (configuración).
- `AGENTS.md` (flujo de Git).
- S1-02 (configuración del tablero).
