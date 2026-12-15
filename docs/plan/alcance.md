# 2. Alcance

[← Índice](../../README.md)

## 2.1 Capacidad

| Dato | Valor |
|---|---|
| Duración | 6 semanas |
| Horas por semana | 20 HH |
| Total | **120 HH** |
| Desarrollador | 1 persona (ajustar si cambia) |

Se recalibra con las horas reales de la bitácora al cierre de cada semana.

## 2.2 Núcleo — obligatorio (semanas 1–4)

- Modelo de dominio en C# con Entity Framework Core Code First: entidades, configuraciones y migraciones sobre SQL Server Express. El esquema del informe 5.3 es referencia funcional, no un script (D11).
- Módulo 1: login, hash de contraseñas, roles, cierre por inactividad.
- Módulo 2: clientes, diseños (con puntadas y ruta de matriz) y órdenes con saldo automático.
- Módulo 3: tablero de estados, tiempo estimado con buffer, historial de cambios de estado, alerta de 120 min.
- Módulo 4: pagos con método, transacciones con rollback, liquidación, cierre de orden, flujo de caja diario.

**Criterio de éxito (fin de semana 4):** el flujo recepción → producción → cobro → cierre corre completo con datos de prueba.

## 2.3 Meta firme (semanas 5–6)

- Acceso desde dispositivo de apoyo por la red local, con firewall y puertos configurados.
- `BackgroundService` de respaldo diario y prueba de restauración.
- Controles de riesgo restantes: formulario resistente a microcortes, monitoreo de RAM/CPU, reporte de órdenes en alerta de retraso, checklist de materiales.
- Atajos de teclado y medición del tiempo real de registro de un pedido.
- Marcha blanca en doble entrada, capacitación y acta de conformidad.

## 2.4 Solo si sobra tiempo

- Reportes financieros adicionales.
- Pulido visual de la interfaz.

## 2.5 Fuera de alcance (informe 3.2)

Nube y acceso remoto externo, integración con Yape/Plin o bancos, inventario de insumos, lectura directa de la bordadora, facturación SUNAT, digitalización de matrices.

## 2.6 Regla de recorte

| Situación | Acción |
|---|---|
| Semana 4 sin flujo completo | Se congela todo lo de 2.3 salvo respaldo y red; se cierra el núcleo bien hecho |
| Semana 5 atrasada | Se recortan atajos de teclado y reportes extra, nunca el respaldo ni las transacciones |
| Semana 6 sin marcha blanca completa | Se acorta la capacitación; la doble entrada no se recorta |

Se recorta siempre desde arriba, nunca la base. Si el desarrollo se atrasa, el taller sigue con el cuaderno (riesgo F2).
