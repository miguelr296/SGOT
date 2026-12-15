# 5. Sprints

[← Índice](../../README.md)

## 5.1 Estructura

- **6 sprints de 1 semana** (iteraciones semanales del informe, 5.1). Cada uno termina en un entregable del [cronograma](cronograma.md).
- **Capacidad:** 20 HH por sprint. Se reservan ≈ 1 h para cierre (capítulo, tag, retro); quedan ≈ 19 h de tareas. Las tablas siguientes suman 20 HH y se ajustan en cada planning.
- **WIP = 1** en desarrollo.

| Sprint | Objetivo | Cierra con |
|---|---|---|
| 1 | Modelo de dominio y diccionario del modelo | Migración inicial aplicada |
| 2 | Seguridad y gestión comercial | Login y formularios operativos |
| 3 | Monitoreo de producción | Tablero y algoritmo de tiempos |
| 4 ⚑ | Caja, liquidación y pruebas | Punto de control: flujo completo |
| 5 | Red local y persistencia | Acceso por hotspot y respaldo activo |
| 6 ⚑ | Marcha blanca y cierre | Acta de conformidad, tag `final` |

> El desglose en historias es una **propuesta** armada desde el WBS del informe (3.4.2) y los controles de riesgo (4.8). Se confirma o ajusta en el planning de cada semana.

## 5.2 Contenido de cada sprint

### Sprint 1 — Modelo de dominio y diccionario del modelo
Detalle de tareas: [tablero Kanban](kanban.md#7-sprint-1--tareas).

### Sprint 2 — Seguridad y gestión comercial

| Historia | HH |
|---|---|
| S2-01 Conectar EF Core a SQL Server Express: cadena de conexión, DbContext, primera migración aplicada y base creada | 3 |
| S2-02 Login, hash BCrypt y roles | 4 |
| S2-03 Cierre de sesión por inactividad y restricción por perfil | 2 |
| S2-04 CRUD de clientes | 2 |
| S2-05 Registro de diseños con validación de puntadas (configuración Fluent API y validación en el dominio) | 3 |
| S2-06 Formulario de órdenes (encabezado y líneas, total y saldo automáticos) | 4 |
| S2-07 Pruebas de los módulos 1 y 2 | 2 |

### Sprint 3 — Monitoreo de producción

| Historia | HH |
|---|---|
| S3-01 Tablero de órdenes activas por fecha de compromiso | 3 |
| S3-02 Cambio de estado con un clic e historial de cambios | 3 |
| S3-03 Algoritmo de tiempo estimado (puntadas ÷ puntadas por minuto) | 3 |
| S3-04 Buffer de imprevistos parametrizable y cola de producción | 4 |
| S3-05 Alerta visual de órdenes con más de 120 min en máquina | 3 |
| S3-06 Pruebas del algoritmo y del tablero | 4 |

### Sprint 4 — Caja y liquidación ⚑

| Historia | HH |
|---|---|
| S4-01 Registro de pagos con método y cuenta por cobrar | 4 |
| S4-02 Transacciones con rollback en cobros | 3 |
| S4-03 Ventana de confirmación de pago (método y monto) | 2 |
| S4-04 Liquidación de saldos y "Orden Cerrada" con saldo 0 | 3 |
| S4-05 Flujo de caja diario y avance de cobertura mensual | 3 |
| S4-06 Cierre operativo y reporte de discrepancias de tiempo | 2 |
| S4-07 Manejo de excepciones (try-catch) y pruebas de carga básicas | 3 |

### Sprint 5 — Red local y persistencia

| Historia | HH |
|---|---|
| S5-01 Kestrel en red local, puertos 5000/5001 y firewall | 3 |
| S5-02 Pruebas de conexión por hotspot desde dispositivo de apoyo | 3 |
| S5-03 IP estática y protocolo de hotspot de respaldo | 2 |
| S5-04 Conservar el formulario en digitación ante microcortes de red | 3 |
| S5-05 `BackgroundService` de respaldo diario `.bak` | 4 |
| S5-06 Prueba de restauración y protocolo de copia externa | 3 |
| S5-07 Monitoreo de consumo de RAM y CPU | 2 |

### Sprint 6 — Marcha blanca y cierre ⚑

| Historia | HH |
|---|---|
| S6-01 Atajos de teclado y medición del tiempo real de registro | 4 |
| S6-02 Reporte "Órdenes en alerta de retraso" | 2 |
| S6-03 Checklist "Materiales en stock" con bloqueo de fecha cercana | 2 |
| S6-04 Despliegue en producción con doble entrada | 4 |
| S6-05 Capacitación y guía rápida de usuario | 2 |
| S6-06 Corrección de errores de la marcha blanca | 3 |
| S6-07 Acta de conformidad, capítulo final y tag `final` | 3 |

## 5.3 Ceremonias (versión de un desarrollador)

| Ceremonia | Cuándo | Duración | Qué se hace |
|---|---|---|---|
| **Planning** | Primer día de la semana | 20–30 min | Confirmar objetivo, ajustar HH de las tarjetas, cargarlas al tablero |
| **Daily** | Cada sesión | 2 min | Tres líneas en la bitácora |
| **Review + retro** | Último día de la semana | 1 h | Probar el entregable, HH reales vs. plan, `/retro`, tag y capítulo |

## 5.4 Definición de terminado (DoD)

Una tarea pasa a **Done** solo si:

- [ ] Está en `main` mediante un PR con `Closes #N`, revisado con esta lista.
- [ ] Compila y las pruebas pasan.
- [ ] Si es una regla o control: está en el [catálogo](../reglas.md) con origen y prueba.
- [ ] Los términos nuevos están en el [glosario](../glosario.md).
- [ ] Las decisiones tomadas están en [decisiones](../decisiones.md).
- [ ] La bitácora está actualizada.

## 5.5 Riesgos del plan

- **Sprint 4 concentra el riesgo del dinero:** si los cobros fallan, el taller pierde liquidez (F3). No se avanza a la semana 5 sin pruebas de pagos.
- **Estimaciones sin medir:** la retro de la semana 1 recalibra las siguientes.
- **Doble entrada:** el informe pide 2 semanas y el cronograma deja 1 (Q5).
