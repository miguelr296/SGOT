# C001 — Modelo Code First

- **Fecha:** 2026-12-13
- **Decisión:** [D11](../docs/decisiones.md#d11--code-first-con-ef-core-como-fuente-del-esquema)
- **Estado:** Aprobada · **Parcialmente sustituida por:** [D27](../docs/decisiones.md) (estados y métodos de pago pasan de catálogo a `enum`)

## Qué dice el informe

La sección 5.3 presenta un modelo de datos ya resuelto: 5.3.1 (modelo lógico, relaciones 1:1 y 1:N), 5.3.2 (tablas), 5.3.3 (modelo físico con tipos como `CHAR(9)`, `VARCHAR(20)`, `DECIMAL(7,2)`) y 5.3.4 (diccionario de datos). El plan original de la semana 1 asumía crear esas tablas con scripts SQL en `db/`.

## Qué se decide

- El esquema se define en C#: entidades, `DbContext` y configuraciones (`IEntityTypeConfiguration`).
- La base se crea y actualiza con migraciones de EF Core. No se escriben `CREATE TABLE` a mano ni se reutiliza una base con el esquema del informe.
- El modelo del informe 5.3 queda como **referencia funcional**: qué datos necesita el taller y qué relaciones existen. Los tipos, longitudes y precisiones se configuran en C# (`HasMaxLength`, `HasPrecision`, `IsRequired`).
- Las "11 tablas" dejan de ser un número fijo; el modelo puede tener más o menos entidades.
- Los catálogos que quedan (`Role`, `GarmentType`, `BusinessParameter`) siguen siendo tablas y se siembran con `HasData` en la migración.

## Por qué

Una sola fuente de verdad, esquema versionado junto con el código, cambios reproducibles y pruebas más simples. El informe describe la solución, no obliga a un script.

## Dónde impacta

- `docs/plan/alcance.md` 2.2: el núcleo ya no dice "11 tablas".
- `docs/plan/cronograma.md` semana 1: actividades y entregable.
- `docs/plan/sprints.md`: objetivo del sprint 1.
- `docs/plan/kanban.md`: S1-03 a S1-08.
- `docs/plan/flujo-de-trabajo.md` 4.3: `db/` deja de ser la fuente del esquema.
- `README.md`: estructura de carpetas.
- `AGENTS.md`: convención Code First.

## Lo que no cambia

Reglas de negocio, dinero en `DECIMAL(7,2)`, estados y métodos de pago como catálogos, cálculo de cola y tiempos en memoria, respaldo `.bak` y pruebas por regla.

**Nota (2026-12-15):** D27 deja sin efecto "estados y métodos de pago como catálogos": pasan a `enum`. El resto de la decisión sigue vigente.
