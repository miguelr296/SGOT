# 3. Cronograma

[← Índice](../../README.md)

Basado en la tabla WBS del informe (3.4.2). Cada semana es un sprint (ver [Sprints](sprints.md)); las tareas están en el [tablero Kanban](kanban.md).

## 3.1 Cronograma

| Sem. | Componente | Actividades principales | HH | Entregable |
|---|---|---|---|---|
| 1 | Requerimientos y modelado lógico | Reglas de negocio, modelo de dominio en C#, migración inicial, claves e índices, diccionario del modelo | 20 | Modelo de dominio, migración inicial y diccionario del modelo aprobados |
| 2 | Seguridad y gestión comercial (Mod. 1 y 2) | Kestrel + ASP.NET Core 8 + EF Core, login, CRUD clientes, diseños y órdenes | 20 | Control de accesos y formularios operativos |
| 3 | Monitoreo de producción (Mod. 3) | Tablero de estados, algoritmo de tiempos con buffer, historial | 20 | Tablero y motor de cálculo validados |
| 4 ⚑ | Caja, liquidación y pruebas (Mod. 4) | Pagos, liquidación, cierre, transacciones, try-catch, pruebas de carga | 20 | Liquidación operativa y pruebas ejecutadas |
| 5 | Red local, seguridad y persistencia | Firewall y puertos, prueba por hotspot, respaldo .bak | 20 | Servidor accesible desde apoyo y respaldo activo |
| 6 ⚑ | Marcha blanca, UX y cierre | Doble entrada, atajos de teclado (medición del registro), capacitación | 20 | Acta de conformidad y sistema en producción |

## 3.2 Puntos de decisión

- **Fin de semana 4:** ¿el flujo completo corre? Si no → regla de recorte del [alcance](alcance.md).
- **Fin de semana 6:** ¿ambos registros coinciden al 100 % en el cierre de caja? Si sí → el SGOT pasa a sistema único.

## 3.3 Riesgos del cronograma

| Riesgo | Mitigación |
|---|---|
| Retraso por desarrollo unipersonal (F2) | MVP congelado; sprints semanales; primero órdenes y caja |
| Bugs en cobros el día de la puesta en marcha (F3) | Transacciones con rollback y doble entrada |
| Estimaciones sin medir | Recalibrar HH cada cierre de semana con la bitácora |
| Marcha blanca de 1 semana vs. 2 semanas de doble entrada del informe | Pregunta abierta Q5 |
