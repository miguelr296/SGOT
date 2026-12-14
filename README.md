# SGOT — Sistema de Gestión de Órdenes y Tiempos

Aplicación web local para **Clivera Bordados** (taller de bordado computarizado, Huacho). Reemplaza el cuaderno físico: registra clientes y órdenes, controla el estado de producción y los tiempos de la bordadora, y asegura el cobro de adelantos y saldos.

Stack: C# · ASP.NET Core 8 · Entity Framework Core · SQL Server Express. Desarrollo: 6 semanas, 120 HH.

## Cómo leer este repositorio

Este README es la portada. La documentación se lee como un informe, en orden:

### Parte I — Plan
1. [Enfoque](docs/plan/enfoque.md)
2. [Alcance](docs/plan/alcance.md)
3. [Cronograma](docs/plan/cronograma.md)
4. [Flujo de trabajo](docs/plan/flujo-de-trabajo.md)
5. [Sprints](docs/plan/sprints.md)
6. [Tablero Kanban](docs/plan/kanban.md)

### Parte II — Desarrollo (un capítulo por semana)
- [Semana 1](docs/capitulos/semana-01.md)
- *(se agrega un capítulo cada semana a partir de la [plantilla](docs/capitulos/_plantilla.md))*

### Anexos
- [Catálogo de reglas y controles de riesgo](docs/reglas.md)
- [Registro de decisiones y preguntas abiertas](docs/decisiones.md)
- [Glosario](docs/glosario.md)
- [Bitácora de sesiones](BITACORA.md)
- [Contexto vivo del proyecto](docs/contexto.md) *(interno)*
- [Informe de origen (PDF)](docs/referencia/PROYECTO_SGOT.pdf) · [texto](docs/referencia/PROYECTO_SGOT.txt)
- [Correcciones al informe de referencia](correcciones/README.md) *(cambios aprobados que contradicen el informe)*

## Cronología del código

Cada semana cerrada se marca con un tag (`semana-01` … `semana-06`, `final`). Cada capítulo enlaza al tag de su semana.

## Estructura

```
sgot/
├── README.md            # portada e índice
├── AGENTS.md            # reglas permanentes para el asistente
├── BITACORA.md          # diario de sesiones y control semanal
├── docs/
│   ├── plan/            # enfoque, alcance, cronograma, flujo, sprints, kanban
│   ├── capitulos/       # un capítulo por semana
│   ├── referencia/      # informe de origen (PDF y texto)
│   ├── contexto.md      # estado vivo del proyecto (interno)
│   ├── reglas.md        # reglas de negocio y controles de riesgo, con prueba
│   ├── decisiones.md    # decisiones (Dnn) y preguntas abiertas (Qn)
│   └── glosario.md      # siglas y términos
├── correcciones/         # cambios aprobados que contradicen el informe de referencia (Cnn)
├── db/                  # scripts de apoyo (datos de prueba, respaldos); el esquema vive en migraciones
├── scripts/             # utilidades de un solo uso (no forman parte del producto)
├── src/                 # código fuente (entidades, DbContext, migraciones)
└── tests/               # pruebas
```

## Ejecución

*(se completa cuando exista el primer entregable funcional)*
