# Anexo C — Glosario

[← Índice](../README.md)

Siglas y términos del proyecto, explicados para quien no conoce el taller ni la gestión de proyectos.

**Regla:** cada término nuevo se agrega aquí en la misma sesión en que aparece.

---

## 1. Taller de bordado

| Término | Significado |
|---|---|
| **Bordadora industrial** | Máquina que borda automáticamente. La de Clivera tiene 4 cabezales: borda 4 prendas a la vez. |
| **Cabezal** | Unidad de la bordadora que sostiene aguja e hilos. Un cabezal inactivo es capacidad perdida. |
| **Puntada** | Cada pasada de aguja. Su cantidad por diseño determina el tiempo de bordado. |
| **Matriz** | Archivo digital de un diseño con sus puntadas, listo para la bordadora. |
| **.EMB / .DST** | Formatos de matriz: `.EMB` (editable, del software de diseño) y `.DST` (el que lee la máquina). |
| **Imagen referencial** | Foto o dibujo del bordado que se guarda junto al diseño como guía visual; no reemplaza la matriz ni se procesa (D28). |
| **Ponchado** | Proceso de convertir un logo en una matriz de puntadas. Se hace en un software externo (fuera de alcance). |
| **Pellón** | Material de refuerzo bajo la tela para bordar. Si falta, la orden no puede entrar a máquina (X2). |
| **Orden** | Pedido de un cliente: prendas, diseño, precio, adelanto y fecha acordada. |
| **Estado de la orden** | Situación de la orden en el taller: En Cola, En Máquina, Terminado o Entregado. Es un `enum` de C#, no una tabla catálogo (D12, D27). |
| **Método de pago** | Efectivo o Transferencia/Yape. Es un `enum` de C#, no una tabla catálogo (D16, D27). |
| **Estado de pago** | Situación del dinero de la orden: Pendiente, Parcial o Liquidado. Es un `enum` de C#, no una tabla catálogo (D15). |
| **Historial de estados** | Registro de cada cambio de estado con fecha, hora y usuario; entidad `OrderStatusHistory`, una fila por cambio (D13, D27). |
| **Cuenta por cobrar** | Control financiero 1:1 con la orden; entidad `Receivable`. Guarda el estado de pago y calcula lo pagado y el saldo desde los pagos de la orden (D15, D24, D29). |
| **Cierre operativo** | Registro único por orden de las métricas al terminar; entidad `OperationalClosure` (D13, R24). |
| **Retraso (DelayMinutes)** | Minutos reales menos minutos estimados en el cierre operativo; negativo si terminó antes. |
| **Desviación porcentual (DeviationPercentage)** | Retraso ÷ tiempo estimado × 100, redondeado a 2 decimales; mide el error de la estimación. |
| **Adelanto** | Pago parcial al hacer el pedido; se registra como el primer `Payment` de la orden (D29). |
| **Saldo pendiente** | Lo que falta pagar de una orden (total − pagos recibidos) (R01). |
| **Pago** | Dinero recibido por una orden; el adelanto es el primer pago y el saldo es lo que falta (R01, D29). |
| **Fecha de compromiso** | Día y hora acordados con el cliente para entregar la orden; ordena la cola de producción (R07). |
| **Línea de la orden** | Cada renglón de un pedido: tipo de prenda, cantidad, precio unitario, bordado y observaciones. Una orden puede tener varias (D21). |
| **Tamaño del bordado** | Ancho × alto del bordado en centímetros; condiciona el bastidor y el tiempo de montaje. |
| **Tiempo estimado** | Minutos que el taller asigna a mano a una orden al tomarla; es el valor que ordena la cola (D22). |
| **Contraste de tiempo** | Comparación entre el tiempo calculado con las puntadas y el estimado manual. No corrige el estimado: avisa fuerte si el calculado lo supera y suave si queda muy por debajo (R27). |
| **Parámetro de negocio** | Valor que el taller ajusta sin tocar el código (puntadas por minuto, buffer, umbrales, tarifas). Se guarda en la tabla `BusinessParameters` con su unidad; si está sin calibrar, el cálculo se detiene en vez de usar un valor inventado (D23, R28). |
| **Tipo de cliente** | Persona natural o empresa. Define si el documento es DNI (8 dígitos) o RUC (11) (D19). |
| **RUC** | Registro Único de Contribuyentes: 11 dígitos que identifican a una empresa. |

## 2. Tecnología

| Término | Significado |
|---|---|
| **ASP.NET Core 8** | Framework web de Microsoft para C#. |
| **Kestrel** | Servidor web integrado de ASP.NET Core; corre en la laptop del taller. |
| **Razor Pages** | Forma de ASP.NET Core de armar páginas con HTML y C#. |
| **Entity Framework Core (EF Core)** | ORM: traduce clases de C# a tablas SQL y viceversa. |
| **Code First** | Forma de trabajar con EF Core en la que el esquema nace de las clases de C# y no de una base ya creada. |
| **Entidad** | Clase de C# que representa una tabla (por ejemplo, `Orden`). |
| **DbContext** | Clase de EF Core que agrupa las entidades y la conexión a la base. |
| **Migración** | Cambio versionado del esquema, generado desde las entidades y aplicado a la base con EF Core. |
| **SQL Server Express** | Edición gratuita de SQL Server, hasta 10 GB por base. |
| **IDENTITY** | Propiedad de SQL Server que numera automáticamente las claves primarias. |
| **PK / FK / UNIQUE** | Clave primaria, clave foránea y restricción de valor único. |
| **CHECK** | Restricción de la base que exige que los valores de una columna cumplan una condición (por ejemplo, un estado permitido o un rango). |
| **SQLite en memoria** | Base relacional embebida que se usa solo en las pruebas de restricciones (`tests/Clivera.Infrastructure.Tests`); no es la base del producto, que es SQL Server Express (D31). |
| **3FN** | Tercera forma normal: diseño de tablas sin redundancia. |
| **DECIMAL(7,2)** | Número con 7 dígitos y 2 decimales; para dinero (evita errores de redondeo). |
| **Transacción / rollback** | Grupo de operaciones que se guardan juntas o no se guardan; el rollback deshace todo si algo falla. |
| **Unit of Work** | Patrón que agrupa los cambios de una operación en una sola transacción. |
| **ACID** | Propiedades que garantizan datos íntegros en una base relacional. |
| **BCrypt / hash** | Forma de guardar contraseñas sin poder leerlas de vuelta. |
| **Data Annotations** | Atributos de C# (`[Required]`, `[Range]`) para validar datos. |
| **BackgroundService** | Servicio de ASP.NET Core que corre tareas en segundo plano, como el respaldo diario. |
| **.bak** | Archivo de respaldo de una base de SQL Server. |
| **Hotspot / zona Wi-Fi** | Red inalámbrica que crea un celular. |
| **SSID** | Nombre de una red Wi-Fi. |
| **localhost / IP estática** | `localhost`: la propia laptop. IP estática: dirección de red fija. |
| **Firewall** | Filtro de Windows que decide qué conexiones entran; hay que abrir los puertos 5000/5001. |
| **Arquitectura hexagonal** | Organización del código con un núcleo (dominio y aplicación) y adaptadores externos (base de datos, web, reloj); el núcleo no conoce a los adaptadores (D25). |
| **Dominio** | Proyecto `Clivera.Domain`: entidades y reglas de negocio puras, sin EF Core ni ASP.NET (D25). |
| **Puerto** | Interfaz que la aplicación define para algo que no controla (guardar órdenes, saber la hora); se declara en `Clivera.Application` (D25). |
| **Adaptador** | Clase de `Clivera.Infrastructure` o `Clivera.Web` que implementa un puerto: EF Core implementa `IOrders`, el reloj del sistema implementa `IClock` (D25). |
| **Caso de uso** | Clase de `Clivera.Application` que orquesta una operación del taller: `RegisterPayment`, `ChangeOrderStatus`, `CloseOrder` (D25). |
| **Agregado** | Conjunto de entidades que se cargan y guardan juntas; la orden con sus líneas y su cuenta por cobrar es un agregado (D25). |
| **Fluent API** | Configuración de EF Core en clases C# (`IEntityTypeConfiguration<T>`) en lugar de atributos sobre la entidad; mantiene el dominio limpio (D25). |
| **SOLID** | Cinco principios de diseño orientado a objetos (responsabilidad única, abierto/cerrado, sustitución de Liskov, segregación de interfaces e inversión de dependencias); aquí se aplican solo donde hay una frontera real (D25). |
| **xUnit** | Framework de pruebas unitarias para .NET; se ejecuta con `dotnet test` (D26). |

## 3. Gestión del proyecto

| Término | Significado |
|---|---|
| **MVP** | Producto mínimo viable: lo esencial que ya aporta valor. |
| **HH** | Horas-hombre de trabajo técnico. |
| **WBS / EDT** | Desglose del trabajo en entregables y actividades. |
| **Sprint** | Periodo fijo de trabajo; aquí, una semana. |
| **Kanban / WIP** | Tablero de estados; WIP es el máximo de tareas en curso a la vez (aquí 1). |
| **Lean** | Enfoque que elimina lo que no aporta valor al usuario. |
| **DoD** | Definición de terminado: lista que debe cumplirse para cerrar una tarea. |
| **PMBOK** | Guía de dirección de proyectos del PMI; el informe la usa para el análisis de riesgos. |
| **MAGERIT** | Metodología española de análisis de riesgos de sistemas de información. |
| **KPI / KRI** | Indicador clave de desempeño / de riesgo. |
| **RPO** | Pérdida máxima de datos tolerable, medida en tiempo (el informe plantea 24 h). |
| **Doble entrada** | Registrar en el cuaderno y en el sistema a la vez durante la marcha blanca. |
| **Marcha blanca** | Periodo de prueba en producción antes de dejar el sistema como único. |
| **Scope creep** | Crecimiento descontrolado del alcance; se evita congelando el MVP. |
| **Pregunta abierta (Qn)** | Duda o contradicción pendiente de resolver; ver [decisiones](decisiones.md). |
| **Corrección (Cnn)** | Cambio aprobado que contradice el informe de referencia; ver [correcciones](../correcciones/README.md). |
