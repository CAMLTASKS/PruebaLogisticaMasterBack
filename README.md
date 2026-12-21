# Plataforma Logística — Backend (.NET 9 + Arquitectura Hexagonal)

Podras ingresar y verla en linea aqui https://crm.jklodevs.com


Este proyecto es el motor backend del sistema de admisión, liquidación tarifaria, seguimiento y auditoría logística. Está pensado para correr en infraestructura **On-Premise** (servidores propios o contenedores Docker con MySQL 8), manteniendo el núcleo del negocio completamente aislado de la base de datos, el framework web o cualquier librería externa.

![Arquitectura On-Premise Backend](docs/arquitectura-onpremise-backend.jpg)

---

## ¿Por qué se tomaron estas decisiones de arquitectura?

En lugar de meter toda la lógica en controladores o servicios gigantes difíciles de probar, el proyecto se armó por capas siguiendo **Arquitectura Hexagonal (Puertos y Adaptadores)** y principios de **DDD**:

- **El Dominio (`Logistics.Domain`) manda y no depende de nadie**: acá viven las reglas reales del negocio (cálculo de peso volumétrico, tope de `1.2 m³`, tope de `$1.500.000 COP`, IVA del `19 %`, generación de factura al remitente y bitácora inmutable `RegistroAuditoria`). Si mañana cambiamos MySQL por PostgreSQL, el dominio ni se entera.
- **Casos de uso separados (`Logistics.Application`)**: cada operación de lectura o escritura tiene su propio caso de uso, su validador de entrada y habla con el mundo exterior únicamente mediante interfaces (puertos).
- **Zero-Trust en las tarifas**: aunque el frontend calcula en vivo para mostrarle al operador cuánto va a costar el envío, el backend nunca confía en esos valores; siempre vuelve a leer las tarifas vigentes desde MySQL y recalcula todo en el servidor antes de guardar.
- **Consecutivo de remesa atómico (`1000001+`)**: se maneja con una tabla contadora transaccional para evitar saltos o números repetidos si dos operadores registran envíos al mismo tiempo.
- **Idempotencia real (`Idempotency-Key`)**: si el operador hace doble clic o se cae el internet justo al guardar, el cliente manda una llave única; el servidor valida el hash SHA-256 del envío y devuelve la misma remesa sin duplicarla (o responde `409 Conflict` si intentan reusar la llave con datos distintos).
- **Bitácora inmutable (`audit_logs`)**: cada cambio de tarifa, escala, usuario o estado/dirección de una guía deja rastro de quién lo hizo (`sub` / `NameIdentifier`), qué cambió, valor anterior, valor nuevo y fecha UTC.
- **Tiempo real con SignalR**: cuando se crea una guía o cambia su estado en `/tracking`, el Hub `/hubs/tracking` (protegido con JWT) avisa al instante a los tableros conectados.
- **Pruebas de arquitectura (`NetArchTest`)**: el pipeline tiene pruebas que fallan automáticamente si alguien intenta referenciar `EntityFrameworkCore` o `Infrastructure` desde `Domain` o `Application`.

---

## Usuarios de prueba (Data Seeding automático)

Al arrancar la API por primera vez (con `Database:RunSeederOnStartup = true`), el sistema crea las tablas base si no existen y siembra de forma idempotente las 32 capitales DANE, los parámetros tarifarios y estos **3 usuarios listos para usar**:

| Usuario | Contraseña | Rol | Acceso |
| :--- | :--- | :--- | :--- |
| `admin.logistica` | `Admision2026*` | `CoordinadorLogistico` | Total (Admisión, Rastreo, Reportes, Parametrías y Auditoría) |
| `coordinador.logistica` | `Admision2026*` | `CoordinadorLogistico` | Total (Admisión, Rastreo, Reportes, Parametrías y Auditoría) |
| `operador.logistica` | `Operador2026*` | `OperadorLogistico` | Operativo (Admisión de envíos, consulta y cambio de estado de guías) |

> Si ya modificaste una tarifa en la base de datos o desde el panel web, el seeder **no la sobrescribe** al reiniciar.

---

## Despliegue rápido con Docker (MySQL + API independientes)

Si quieres levantar el backend completo desde cero con su propia base de datos MySQL 8 en contenedores:

1. Asegúrate de tener **Docker Desktop** corriendo.
2. Desde la raíz de este repositorio (`PruebaLogisticaMasterBack`), ejecuta:

```bash
docker compose up -d --build
```

3. Esto levanta:
   - **`logistics-mysql`**: MySQL 8.0 en el puerto `3307` del host (base `logistics_db`, usuario `logistics_user`).
   - **`logistics-api`**: La API .NET 9 en `http://localhost:5211`.
4. La API espera automáticamente a que MySQL esté saludable, crea el esquema (`EnsureCreatedAsync` + tablas `audit_logs` e `idempotency_records`), siembra los datos y queda lista en:
   - **Swagger**: `http://localhost:5211/swagger`
   - **Healthcheck**: `http://localhost:5211/health`

Para detener los contenedores:

```bash
docker compose down
```

*(Si quieres borrar también el volumen de la base de datos para empezar limpio: `docker compose down -v`.)*

---

## Despliegue y ejecución local (sin Docker)

### Paso 1: Base de datos MySQL
1. Ten un servidor **MySQL 8.x** corriendo (local en Windows o en WSL).
2. Crea la base de datos si aún no existe:
   ```sql
   CREATE DATABASE IF NOT EXISTS logistics_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
   ```
3. Configura la cadena de conexión en `src/Logistics.Api/appsettings.Development.json` (o mediante User Secrets / variables de entorno):
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Port=3306;Database=logistics_db;User=root;Password=TU_CLAVE;"
   }
   ```
4. No necesitas correr scripts manuales para empezar: al iniciar la API con `Database:RunSeederOnStartup=true`, `SembradorDatosLogistica` ejecuta `EnsureCreatedAsync`, asegura las columnas de seguimiento (`tracking_status`, `tracking_note`, `updated_at`) y crea las tablas `audit_logs` e `idempotency_records` si faltan.

### Paso 2: Ejecutar la API
Desde la raíz del proyecto:

```bash
dotnet restore
dotnet run --project src/Logistics.Api/Logistics.Api.csproj
```

La API quedará escuchando en `https://localhost:7184` y `http://localhost:5211` (Swagger disponible en `/swagger`).

---

## Comandos para ejecutar las pruebas

Puedes correr cada suite de pruebas de forma independiente o todas juntas:

```bash
# Todas las pruebas de la solución
dotnet test

# Solo pruebas unitarias de Dominio (reglas tarifarias, límites, entidades)
dotnet test tests/Logistics.Domain.Tests/Logistics.Domain.Tests.csproj

# Solo pruebas unitarias de Aplicación (casos de uso, idempotencia, validadores)
dotnet test tests/Logistics.Application.Tests/Logistics.Application.Tests.csproj

# Solo pruebas automatizadas de Arquitectura Hexagonal (NetArchTest)
dotnet test tests/Logistics.Architecture.Tests/Logistics.Architecture.Tests.csproj
```
