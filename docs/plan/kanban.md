# 6. Tablero Kanban

[← Índice](../../README.md)

## 6.1 Herramienta

**GitHub Projects** (tablero del propio repositorio).

- Cada tarjeta es un **Issue** de GitHub.
- Cada sprint es una **Iteración** (campo *Iteration* de 1 semana).
- Al abrir un PR se escribe `Closes #N` y la tarjeta pasa sola a Done al hacer merge.

## 6.2 Columnas

Son los cuatro estados del informe (5.1).

| Columna | Qué contiene | Límite WIP |
|---|---|---|
| **Backlog** | Tareas de la semana, detalladas y pendientes | — |
| **In progress** | Lo que se trabaja ahora | **1** |
| **In review** | PR abierto o funcionalidad en verificación | **2** |
| **Done** | Cumple la [definición de terminado](sprints.md#54-definición-de-terminado-dod) | — |

El límite WIP solo se muestra en rojo en GitHub; no se impone solo. Si **In review** llega a 2, se cierra eso antes de empezar algo nuevo.

## 6.2.1 Configuración de GitHub Projects (una sola vez, tarjeta S1-02)

1. Crear el proyecto: perfil → *Projects* → *New project* → plantilla **Kanban**.
2. Vincularlo al repositorio (*Projects → Link a project*).
3. Renombrar las opciones del campo `Status` a: Backlog, In progress, In review, Done. Borrar la opción `Ready` que trae la plantilla.
4. Límites WIP: menú **⋯** de la columna → *Set limit*.
5. Campos: `Sprint` (*Iteration*, 1 semana), `Estimación` (*Number*, horas), `Prioridad` (*Single select*: Núcleo, Si alcanza).
6. Etiquetas del repo: `codigo`, `pruebas`, `docs`, `configuracion`, `riesgo`.
7. Automatizaciones (*Workflows*): *Item closed → Done*, *Pull request merged → Done*, *Auto-add to project*.
8. Cargar tarjetas: **+ Add item** → título con ID → **⋯ → Convert to issue**.

> Si la interfaz no coincide (GitHub la cambia seguido), comparar con una captura antes de improvisar.

## 6.3 Cómo se define una tarea

```
Objetivo del sprint  →  Historias  →  Tareas (tarjetas)
"módulo de caja"        "cobros seguros"   "S4-02 Transacciones con rollback en cobros"
```

1. **Título = verbo + resultado.**
2. **Tamaño: 1 a 4 h.** Cabe en una sesión; si es más grande, se divide.
3. **Criterio de aceptación verificable:** una frase que diga cómo saber que está terminada.
4. **Dependencias explícitas** (`Blocked by`) en la tarjeta que espera.
5. **Si toca una regla o control:** enlazar su ID de [reglas.md](../reglas.md).

### Plantilla de tarjeta (descripción del Issue)

```
**ID:** S1-04
**Tipo:** codigo · pruebas · docs · configuracion · riesgo
**Estimación:** 2 h
**Reglas relacionadas:** R23
**Criterio de aceptación:**
**Depende de:**
**Notas:**
```

## 7. Sprint 1 — tareas

Entregable: modelo de dominio en C# con migración inicial y diccionario del modelo aprobados. Total: 20 HH. *(Desglose propuesto; ajustar en el planning.)*

| ID | Tarea | Tipo | HH | Criterio de aceptación | Depende de |
|---|---|---|---|---|---|
| S1-01 | Levantar y validar las reglas de negocio del taller | docs | 3 | Reglas R01–R24 revisadas contra el informe y el taller; dudas anotadas como Qn | — |
| S1-02 | Crear repositorio, estructura de carpetas y tablero | configuracion | 2 | Repo con la estructura del README; tablero con 4 columnas y las 8 tarjetas cargadas | — |
| S1-03 | Resolver preguntas abiertas que afectan el modelo | docs | 2 | Q3 y la segunda mitad de Q9 (`IdOrden` en `CuentaPorCobrar`) resueltas y registradas como Dnn; Q8, Q15 y C005 ya están cerradas | S1-01 |
| S1-04 | Crear solución, proyectos y entidades de catálogo y configuración, y sembrar sus valores (roles, tipos de prenda, parámetros de negocio) | codigo | 3 | Solución Clivera.sln con los cuatro proyectos de D25 y el proyecto de pruebas de D26, con las referencias en el sentido de D25; entidades y configuraciones Fluent API en Clivera.Infrastructure (nombres provisionales sujetos al código, D25); la migración siembra los valores iniciales con `HasData`; los estados de orden, los métodos de pago y el estado de pago son `enum` (D15, D27), sin tablas; se siembran los siete parámetros de negocio con valor `NULL` donde el taller no lo fijó (D23) | S1-02, S1-03 |
| S1-05 | Crear entidades núcleo (clientes, diseños, usuarios, órdenes y líneas de orden) | codigo | 3 | Entidades creadas con configuración Fluent API en Clivera.Infrastructure, sin Data Annotations (D25); la migración las crea con sus longitudes y precisión; la orden tiene una o más líneas (D21); el pago inicial del agregado Orden queda modelado como Payment (D29) | S1-04 |
| S1-06 | Crear entidades financieras y de cierre (CuentaPorCobrar, CierreOperativo, HistorialEstadoOrden) | codigo | 3 | Entidades creadas; relaciones 1:1 y 1:N configuradas; migración `ReceivablesAndClosures` generada (no aplicada; se aplica en S2-01); `Payment` ya existe desde S1-05 | S1-05 |
| S1-07 | Definir claves, índices y restricciones en EF Core | codigo | 2 | PK, FK, UNIQUE, longitudes y precisión configuradas; `CHECK` e índice de cola en la migración `Constraints` generada (no aplicada; se aplica en S2-01); insertar un registro huérfano falla | S1-06 |
| S1-08 | Cerrar diccionario del modelo y revisar las entidades | docs | 2 | Diccionario propio actualizado desde las entidades (no el del capítulo 5, obsoleto por D11); modelo revisado contra el informe como referencia funcional; capítulo de la semana 1; parámetros de `ParametroNegocio` que sigan en `NULL` anotados | S1-07 |

Issues del sprint: S1-01 [#1](https://github.com/miguelr296/SGOT/issues/1) · S1-02 [#2](https://github.com/miguelr296/SGOT/issues/2) · S1-03 [#3](https://github.com/miguelr296/SGOT/issues/3) · S1-04 [#4](https://github.com/miguelr296/SGOT/issues/4) · S1-05 [#5](https://github.com/miguelr296/SGOT/issues/5) · S1-06 [#6](https://github.com/miguelr296/SGOT/issues/6) · S1-07 [#7](https://github.com/miguelr296/SGOT/issues/7) · S1-08 [#8](https://github.com/miguelr296/SGOT/issues/8).
