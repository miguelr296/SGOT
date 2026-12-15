# 1. Enfoque

[← Índice](../../README.md)

## 1.1 Problema

Clivera Bordados opera con una sola persona y un cuaderno físico. No registra los minutos reales por diseño, controla adelantos y saldos a mano (riesgo de omisiones en horas de alta afluencia) y todo el historial depende de un cuaderno que puede extraviarse o deteriorarse. Con alquiler de S/ 580 y un préstamo de S/ 15,000 por pagar, cada error de caja o de tiempo pega directo en la liquidez.

## 1.2 Propuesta

Un sistema web local que centraliza cuatro cosas:

| Módulo | Pregunta que responde |
|---|---|
| Seguridad y accesos | ¿Quién puede ver y cambiar qué? |
| Gestión comercial | ¿Qué pidió cada cliente, cuánto costó y cuánto falta pagar? |
| Monitoreo de producción | ¿Qué hay en cola, qué está en máquina y cuánto tardará? |
| Caja y liquidación | ¿Cuánto entró hoy, por qué método, y qué órdenes se pueden cerrar? |

## 1.3 Contexto técnico

- Servidor: la laptop del taller (Intel Core i5, 16 GB RAM, SSD), que también se usa para diseñar matrices.
- Clientes: celular o tablet del operador de apoyo, por la red del hotspot del celular.
- Sin internet obligatorio, sin hosting, sin licencias.

## 1.4 Fuente de requisitos

El informe `docs/referencia/PROYECTO_SGOT.pdf` define objetivos (OE1–OE4), alcance, riesgos (F1–X2) y modelo de datos. Las reglas derivadas están en el [catálogo](../reglas.md), cada una con su sección de origen. Lo que el informe no define se marca como `SUPUESTO` o como pregunta abierta (Qn).

## 1.5 Prioridades

1. Integridad del dinero: saldos y pagos correctos (OE1, riesgo F3).
2. Datos que no se pierden: respaldo automático (OE4, riesgo D4).
3. Registro tan rápido como el cuaderno: la toma real de pedido es de 3 a 5 min, sin tope de campos (riesgo E3, C005).
4. Tiempos confiables para estimar entregas (OE3, riesgos D2 y D3).

## 1.6 Cómo se demuestra el valor

- Entrega con doble entrada (cuaderno y SGOT en paralelo): el sistema solo pasa a ser único cuando ambos coinciden al 100 % en el cierre de caja (informe 4.1.3).
- Indicadores del informe 4.9: adopción 100 %, descuadre S/ 0.00, órdenes sin matriz 0, respaldo 100 %.
