# CLAUDE.md — Sistema Hospital (instrucciones comunes para todos los módulos)

Instrucciones para Claude Code. Este archivo es **idéntico en todos los módulos**; lo
propio de cada equipo vive en estos archivos:

| Fuente | Contenido |
|---|---|
| `ModulosHospital/` | Requerimiento del profesor de cada módulo: objetivo, actividades y departamentos relacionados. El archivo del módulo propio se indica en `equipo.md` |
| `equipo.md` | Nombre del módulo, archivo de su requerimiento, prefijo `{Modulo}` de la solución e integrantes con su identidad de Git |
| GitHub Issues | Casos de uso y tareas del módulo, cada uno asignado a un integrante |
| `peticiones-modulos-enviadas.md` | Lo que este módulo pide a otros módulos |
| `peticiones-modulos-recibidas.md` | Lo que otros módulos piden a este módulo |

En este archivo, `{Modulo}` es el prefijo definido en `equipo.md` (por ejemplo, `ConsultaExterna`).

Si una instrucción de este archivo choca con lo que pide la persona en la sesión, o si algo
no está definido aquí, Claude Code se detiene y pregunta antes de actuar.

---

## 1. Reglas del proyecto

- El sistema Hospital se compone de módulos independientes, uno por departamento. Cada módulo
  tiene su propia API, su propia base de datos y su propia interfaz.
- El requerimiento del módulo (en `ModulosHospital/`) y sus casos de uso (en los Issues) son la
  base. Se construye exactamente lo que piden: los huecos restan puntos y lo que sobra se
  elimina. De `ModulosHospital/` solo se toman los requerimientos.
- Solo existen los controllers, endpoints, páginas y tablas que algún caso de uso necesita.
- El código sin uso, o que no se puede cubrir con pruebas, se elimina.
- Nada que involucre dinero: sin precios, cobros, caja, facturación ni nómina.
- El código pasa una auditoría contra los estándares de este archivo.
- Un módulo nunca accede a la base de datos de otro. La comunicación entre módulos es solo por
  la API externa (sección 5) y el socket (sección 6). No hay bus de mensajes ni eventos
  asíncronos entre módulos.

---

## 2. Stack

| Área | Tecnología |
|---|---|
| Plataforma | .NET 10, ASP.NET Core |
| CQRS | MediatR **12.5.0** (última versión MIT; no actualizar a 13 o superior, que requieren licencia) |
| Acceso a datos | Dapper + Npgsql |
| Base de datos | PostgreSQL 18: una principal (escritura) y una réplica (lectura) |
| API | Controllers, JWT Bearer, Swagger (Swashbuckle) |
| Tiempo real | SignalR |
| Interfaz | Razor Pages con patrón MVVM y Bootstrap |
| Simuladores | WireMock (`wiremock/wiremock`) para módulos que aún no están disponibles |
| Pruebas | xUnit, WebApplicationFactory, coverlet |
| Contenedores | Docker y Docker Compose |
| CI/CD | GitHub Actions |

Paquetes NuGet:

- Versión fija, sin rangos ni comodines.
- Solo los paquetes que el código usa.
- `Directory.Build.props` activa la auditoría de NuGet (`NuGetAudit=true`,
  `NuGetAuditMode=all`) y trata como error las advertencias `NU1901`–`NU1904`, de modo que
  `dotnet restore` falla si hay un paquete con vulnerabilidades conocidas, directo o
  transitivo.

---

## 3. Estructura de la solución

```
{Modulo}.sln
Directory.Build.props
{Modulo}.Api/                    Controllers/Interna, Controllers/Externa, Hubs/, Program.cs,
                                 appsettings*.json, Dockerfile
{Modulo}.Api.Application/        Commands/, Queries/ (un folder por caso de uso con su
                                 Command o Query y su Handler), Interfaces/, Resultados/,
                                 DependencyContainer.cs
{Modulo}.Api.Domain/             Entidades/, Enums/, Constantes/, dtos/requests,
                                 dtos/responses, POCOS/
{Modulo}.Api.Infrastructure/     Context/ (conexiones), Repository/, services/,
                                 DependencyContainer.cs
{Modulo}.Web/                    Models/, Services/, Pages/, wwwroot/, Program.cs, Dockerfile
{Modulo}.Api.Test/               config/, controllers/, hubs/, Fallas/, Helpers/, BaseDatos/
{Modulo}.Web.Test/               config/, pages/, Helpers/
database/                        scripts/ (esquema numerado) y replicacion/
simuladores/                     Un folder por módulo simulado, con sus mappings de WireMock
.github/workflows/               actions.yaml, actionsvariables.yaml
.githooks/                       commit-msg
.claude/                         settings.json
docker-compose.yml, .env.example, .gitattributes, .gitignore, README.md
CLAUDE.md, equipo.md, peticiones-modulos-enviadas.md, peticiones-modulos-recibidas.md
ModulosHospital/                 Requerimientos de los 11 módulos
```

Dependencias permitidas:

- `Domain` no depende de ningún proyecto.
- `Application` depende de `Domain`.
- `Infrastructure` depende de `Application`.
- `Api` depende de `Application` e `Infrastructure`.
- `Web` no referencia ningún proyecto de la API: la consume solo por HTTP.

Cada proyecto registra sus servicios en su propio `DependencyContainer.cs`.

---

## 4. CQRS con MediatR

- Cada caso de uso es un **Command** (cambia datos) o una **Query** (solo lee), con su propio
  handler.
- El controller no tiene lógica: arma el command o la query, lo envía con `ISender.Send(...)` y
  convierte el resultado en la respuesta HTTP.
- Los handlers no lanzan excepciones por reglas de negocio. Regresan un `Resultado` con el valor
  o con la lista de errores y su tipo de falla:

  | Tipo de falla | Respuesta HTTP |
  |---|---|
  | `Validacion` | 400 |
  | `NoEncontrado` | 404 |
  | `Duplicado` | 409 |
  | `ServicioExterno` (otro módulo no respondió o falló) | 503 |

- Toda respuesta de error usa el formato `{ "errors": [ "..." ] }`.
- Los commands usan la conexión de **escritura**; las queries, la de **lectura**. Si un command
  necesita revisar datos antes de guardar, los lee de la principal, porque la réplica puede ir
  unos segundos atrasada.
- Sin Event Sourcing.

---

## 5. API: interna y externa

Un solo proyecto, `{Modulo}.Api`, con dos grupos de rutas:

| Grupo | Ruta base | Consumidor | Acceso |
|---|---|---|---|
| Interna | `/api/interna/...` | La interfaz `{Modulo}.Web` del propio módulo | JWT de usuarios del módulo, con sus roles |
| Externa | `/api/externa/v1/...` | Otros módulos del hospital | JWT de cuentas de servicio de otros módulos |

- Los controllers de cada grupo viven en `Controllers/Interna` y `Controllers/Externa`.
- La API externa solo expone los endpoints acordados en `peticiones-modulos-recibidas.md`. Sus
  DTOs son propios y estables; un cambio incompatible se publica como `v2` sin romper `v1`.
- **Autenticación:** el módulo emite sus propios tokens en `POST api/auth/token`, tanto para
  usuarios como para cuentas de servicio. La configuración del JWT va en `appsettings`; la llave
  de firma, solo en variables de entorno. Cada grupo tiene su política de autorización y todo
  controller, salvo el de autenticación, la exige. Esto se mantiene mientras Seguridad
  Informática no publique un servicio de autenticación común; si se acuerda uno, el cambio
  entra como petición (sección 15).
- **Identificadores:** nunca se manda un ID de la base de datos en el JSON. Cada recurso se
  identifica con su `clave` (UUID), un folio o una clave de negocio única (ver sección 7).
- **Swagger** es obligatorio:
  - Dos documentos: `interna` y `externa-v1`.
  - Botón *Authorize* para el token Bearer.
  - Esquemas ocultos (`DefaultModelsExpandDepth(-1)`).
  - Sin prueba propia.

---

## 6. Socket de disponibilidad (SignalR)

- Hub en `/hubs/disponibilidad`, dentro de `{Modulo}.Api/Hubs`.
- Notifica en tiempo real los cambios de disponibilidad de los recursos que administra el
  módulo, como salas, quirófanos, consultorios o medicamentos. Solo se notifican los
  recursos que algún caso de uso o alguna petición aceptada requiera.
- El hub solo emite; los clientes no modifican nada por el socket. Los cambios ocurren mediante
  commands, y el handler notifica **después** de confirmar la transacción, a través de una
  interfaz definida en `Application` e implementada en `Api` con `IHubContext`.
- Exige JWT. Para WebSockets, el token llega en el query string `access_token`; se lee en
  `JwtBearerEvents.OnMessageReceived` solo para rutas que empiezan con `/hubs`.
- Los nombres de los mensajes son constantes, y los payloads usan claves públicas, nunca IDs de
  base de datos.
- Qué recursos se notifican y qué módulos escuchan se acuerda en los archivos de peticiones.

---

## 7. Base de datos

- **PostgreSQL 18 con dos servidores:** la principal y una réplica en *streaming replication*
  (*hot standby*).
- **Cadenas de conexión:** `ConnectionStrings:Escritura` (principal) y
  `ConnectionStrings:Lectura` (réplica). Los valores reales solo van en variables de entorno.
- **Esquema:** scripts SQL versionados y numerados en `database/scripts/`. Los ejecuta el
  contenedor de la principal al inicializarse; la réplica recibe el esquema por la replicación.
- **Llaves:**
  - `id bigint GENERATED ALWAYS AS IDENTITY` como llave primaria. Es interna y nunca sale de la
    API.
  - `clave uuid NOT NULL UNIQUE DEFAULT uuidv7()` como identificador público.
  - Las referencias a datos de otro módulo guardan la `clave` pública de ese módulo, sin llave
    foránea.
- **Repositorio genérico:**
  - Todo acceso a datos pasa por un `IRepository<T>` genérico. La interfaz vive en
    `Application/Interfaces` y su implementación con Dapper, en `Infrastructure/Repository`.
  - Solo tiene los métodos que algún caso de uso usa.
  - Cada entidad declara como constantes su tabla y sus columnas, con `DbType` y tamaño. El
    repositorio arma con ellas el SQL parametrizado (sección 9).
  - Una consulta que no cabe en el genérico va en un repositorio específico que lo extiende
    (`ICitasRepository : IRepository<Cita>`), nunca en el handler.
  - El repositorio recibe la conexión que corresponde: escritura en los commands y lectura en
    las queries (sección 4).
- **Transacciones:** todo command que escribe en más de una tabla usa una transacción, y sus
  repositorios comparten esa misma conexión y transacción. Si algo falla a mitad, se hace
  rollback.
- **Docker (cambios de PostgreSQL 18):**
  - Imagen oficial `postgres:18`.
  - El volumen se monta en `/var/lib/postgresql`, no en `/var/lib/postgresql/data`.
  - La replicación usa `scram-sha-256`, no MD5.

---

## 8. Interfaz con MVVM

Proyecto `{Modulo}.Web` con Razor Pages:

| Capa MVVM | Dónde vive | Responsabilidad |
|---|---|---|
| Model | `Models/` y `Services/` | DTOs de la API interna y un cliente HTTP tipado por recurso que llama a `/api/interna` con el JWT |
| ViewModel | El `PageModel` de cada página (`Pages/**/*.cshtml.cs`) | Estado de la página, propiedades enlazadas con su validación y handlers `OnGet`/`OnPost` que usan los servicios |
| View | `Pages/**/*.cshtml` | Solo muestra y enlaza datos del ViewModel; sin lógica ni llamadas HTTP |

- **Inicio de sesión:** una página obtiene el JWT de `POST api/auth/token` y lo guarda en una
  cookie `HttpOnly`, `Secure` y `SameSite=Strict`. La Web usa autenticación por cookie.
- **Bootstrap** para el estilo. Bootstrap y todo recurso estático (CSS, JS, fuentes, cliente de
  SignalR) se sirven desde `wwwroot/lib`, nunca desde un CDN, para que la
  `Content-Security-Policy` quede en `'self'`.
- Solo existen las páginas que piden los casos de uso.
- Si una página necesita escuchar el socket, Claude Code propone al equipo cómo entregar el
  token al cliente JavaScript antes de implementarlo, porque la cookie es `HttpOnly`.

---

## 9. Seguridad

- **Inyección SQL:**
  - Nunca se concatena en el SQL un valor que venga del usuario.
  - Todo valor va como parámetro de Dapper con `DbType` y tamaño exactos, iguales a los de la
    columna.
  - El SQL dinámico del PATCH arma el `SET` solo con columnas de una lista blanca, y los valores
    también van como parámetros.
- **XSS:**
  - En Razor todo dato se muestra con `@`; nunca `Html.Raw` con datos del usuario.
  - En JavaScript se usa `textContent`, nunca `innerHTML`.
  - Se envía el encabezado `Content-Security-Policy` con origen `'self'`.
- **CSRF:**
  - Todo formulario de la Web lleva token antifalsificación (Razor Pages lo valida en los
    POST, y el form tag helper lo agrega solo).
  - La API no usa cookies, solo JWT en el encabezado `Authorization`, así que no es vulnerable a
    CSRF.
- **Rate limiter:**
  - Middleware de ASP.NET Core (`AddRateLimiter` y `UseRateLimiter`).
  - Límite más estricto en `POST api/auth/token`.
  - Al superar el límite responde 429 con el formato de errores.
  - Los límites van en `appsettings`.
- **Secretos:**
  - Contraseñas, llaves y cadenas de conexión reales viven solo en `.env` (no versionado) y en
    GitHub Secrets.
  - `.env.example` lista los nombres sin valores.
  - Las credenciales de cuentas de servicio de otros módulos nunca se escriben en archivos del
    repositorio.

---

## 10. Código limpio

- Una función con más de 4 parámetros recibe un objeto que los agrupe.
- Menos de 4 condicionales por función.
- `using` / `await using` en todo lo que maneja recursos (conexiones, transacciones, streams).
- Async de principio a fin; nunca `.Result` ni `.Wait()`.
- `List<T>` en lugar de arreglos.
- Sin valores mágicos: enums (`nameof(Enum.Valor)`) y constantes.
- La hora se obtiene de un `TimeProvider` inyectado, nunca de `DateTime.Now` directamente, para
  poder fijar el reloj en las pruebas.
- Nombres del dominio en español y sufijos técnicos en inglés: `AgendarCitaCommand`,
  `CitasController`, `CitaResponse`.

---

## 11. Pruebas y cobertura

**Regla principal:** cada caso de uso es exactamente **una prueba dinámica**, y todas entran por
los controllers (en la Web, por las páginas). El éxito y la falla son casos distintos de esa
prueba. No hay pruebas directas a handlers ni a reglas.

**Cómo se escriben:**

- xUnit + `WebApplicationFactory` + `IClassFixture`, con `GetToken()` y Bearer.
- `[Theory]` + `[InlineData]` con la misma configuración. Los datos van en el `[InlineData]`,
  no escritos dentro del método.
- JWT: una prueba con credenciales válidas, una con credenciales inválidas, y una por cada
  controller protegido que revisa que ningún endpoint responda sin token.
- Usuarios de prueba dedicados por escenario, para que el orden de ejecución no importe.

**Qué debe revisar cada prueba:**

- Los rechazos revisan que no se haya guardado nada.
- El rollback se prueba con un repositorio que falla a mitad del guardado (carpeta `Fallas/`).
- Cada protección de seguridad tiene su prueba por controller: superar el límite y recibir 429,
  o enviar un formulario sin token antifalsificación y recibir 400.
- Cada notificación del socket se prueba con un cliente de SignalR conectado al servidor de
  pruebas.

**Infraestructura de pruebas:**

| Carpeta | Contenido |
|---|---|
| `config/` | La `WebApplicationFactory` |
| `Helpers/` | `ApiCliente` y `Rutas` |
| `BaseDatos/` | Datos de prueba |
| — | Reloj fijo con `FakeTimeProvider` |

- En `{Modulo}.Web.Test`, los clientes HTTP de la Web se conectan al servidor de pruebas de la
  API, no a una API real.
- **Base de datos de pruebas:** PostgreSQL 18 real, en una base exclusiva para pruebas creada
  con los mismos scripts; nunca la base de desarrollo. Las dos cadenas de conexión apuntan a la
  principal, porque el retraso de la réplica volvería intermitentes las pruebas.

**Cobertura:**

- Lo más alta posible, excluyendo solo el código generado (`[GeneratedCode]`,
  `[CompilerGenerated]`).
- Mínimo obligatorio: **80 % de branches**. Por debajo de eso, el CI falla.
- Formato OpenCover, con coverlet.msbuild:

  ```bash
  dotnet test -c Release /p:CollectCoverage=true /p:CoverletOutputFormat=opencover \
    /p:Threshold=80 /p:ThresholdType=branch /p:ThresholdStat=total
  ```

---

## 12. Docker

- **Todo corre en contenedores:** `api`, `web`, `db-principal`, `db-replica` y, mientras haga
  falta, un contenedor de WireMock por cada módulo simulado (perfil `simuladores` de Compose,
  que se activa desde `.env`).
- **Dockerfile de cada aplicación:**
  - Es de solo ejecución (`mcr.microsoft.com/dotnet/aspnet:10.0`).
  - Copia la salida de `dotnet publish`, la misma que publica el CD.
  - Corre con usuario sin privilegios.
- **Uso local:**
  ```bash
  dotnet publish {Modulo}.Api -c Release -o publish/{Modulo}.Api
  dotnet publish {Modulo}.Web -c Release -o publish/{Modulo}.Web
  docker compose up -d --build
  ```
- **Configuración:**
  - `.env` define puertos, contraseñas y llaves.
  - Los puertos son configurables para que varios módulos puedan correr en la misma máquina sin
    chocar.
  - `publish/` y `.env` van en `.gitignore`.
- **Arranque:**
  - Cada servicio tiene *healthcheck*.
  - `api` espera a que las bases estén sanas; `web` espera a la `api`.
- **Réplica:**
  - Al iniciar con el volumen vacío, se clona de la principal con `pg_basebackup -R`.
  - La principal crea el rol de replicación y su regla en `pg_hba.conf` con los scripts de
    `database/replicacion/`.

---

## 13. GitHub Actions

Dos workflows en `.github/workflows/`:

| Archivo | Propósito | Se ejecuta en | Pasos |
|---|---|---|---|
| `actions.yaml` | CI | `pull_request` y `push` a `main` | restore (falla con paquetes vulnerables) → build → crear la base de pruebas con los scripts → pruebas con cobertura (falla con menos de 80 % de branches) → subir el reporte como artifact |
| `actionsvariables.yaml` | CD | `push` a `main` y `workflow_dispatch` | restore → build → `dotnet publish` de Api y Web → subir artifact → deploy por SSH |

- **CI:** usa PostgreSQL 18 como `services` del job.
- **Artifacts:** el de publicación y el de cobertura usan `retention-days: 1`.
- **Deploy:**
  1. Descarga el artifact.
  2. Copia por `scp` la publicación, `docker-compose.yml`, los Dockerfiles y `database/` a la
     ruta del servidor del profesor.
  3. Genera el `.env` del servidor a partir de los secrets.
  4. Ejecuta `docker compose up -d --build` por `ssh`.
  
  Usa `ssh` y `scp` directamente, sin acciones de terceros.
- **Variables y secrets** (*Settings → Secrets and variables → Actions*). Toda la configuración
  del CD sale de aquí:
  - Variables: `DEPLOY_HOST`, `DEPLOY_PORT`, `DEPLOY_USER`, `DEPLOY_PATH`.
  - Secrets: `DEPLOY_SSH_KEY`, `DEPLOY_KNOWN_HOSTS` y cada valor secreto de `.env.example`.
- **Buenas prácticas:**
  - Acciones con versión fija.
  - `permissions` mínimos (`contents: read`).
  - Ningún secreto impreso en el log.

---

## 14. Flujo de trabajo: turnos, autoría y pull requests

`equipo.md` indica el modo de trabajo del equipo. En el modo **turnos en una misma máquina**,
cada turno lo trabaja un integrante y todos los commits de ese turno quedan a su nombre. Si
cada integrante trabaja en su propia máquina, configura su identidad una sola vez y se omiten
los pasos de cambio de identidad (14.3, pasos 1–4, y 14.5, paso 3).

### 14.1 Reglas de autoría (obligatorias)

1. Cada commit se hace a nombre del integrante del turno, es decir, la persona presente que
   dirige el trabajo y revisa lo que genera Claude Code.
2. Claude Code nunca hace commits a nombre de un integrante que no está en la sesión, ni usa
   `--author`, `GIT_AUTHOR_*` ni otro mecanismo para asignar trabajo a otra persona.
3. Si no está claro quién trabaja, Claude Code pregunta y no hace commits hasta saberlo.
4. Claude Code no cambia de identidad a mitad del turno, salvo que la persona presente lo pida
   porque otro integrante toma el turno.
5. Claude Code nunca maneja contraseñas ni tokens; cada integrante inicia sesión en persona.
6. Ningún commit, pull request ni comentario lleva atribución a Claude o a Claude Code:
   sin `Co-Authored-By`, sin "Generated with Claude Code" y sin `Claude-Session`.
   - `.claude/settings.json` desactiva la atribución (`attribution.commit` y
     `attribution.pr` vacíos).
   - El hook `.githooks/commit-msg` elimina cualquier línea de ese tipo que llegue a colarse.

### 14.2 Configuración inicial (la hacen los integrantes, una sola vez)

1. El dueño del repositorio agrega a los demás en *Settings → Collaborators*.
2. En *Settings → General → Pull Requests* se deja activo solo *Allow merge commits*.
3. Protección de `main` (*Settings → Branches*):
   - Exige pull request con 1 aprobación.
   - Exige que el job de `actions.yaml` pase.
   - Prohíbe push directo.
4. Cada integrante ejecuta `gh auth login` en persona. Si el navegador ya tiene otra cuenta
   abierta, autoriza el código en una ventana de incógnito en `https://github.com/login/device`.
5. Una vez en la máquina y una vez en el repositorio:
   ```bash
   gh auth setup-git
   git config --global --unset user.name
   git config --global --unset user.email
   git config --global user.useConfigOnly true
   git config core.hooksPath .githooks
   ```

### 14.3 Inicio de turno

1. Preguntar: "¿Qué integrante está trabajando en este turno?"
2. Tomar sus datos de `equipo.md`. Si falta alguno, detenerse y pedirlo.
3. Configurar la identidad del turno:
   ```bash
   git config user.name  "<nombre>"
   git config user.email "<email noreply>"
   gh auth switch --user <usuario>
   ```
4. Verificar y mostrar a la persona el resultado de `git config user.name`,
   `git config user.email` y `gh auth status`. Si algo no coincide, detenerse.
5. Mostrar sus issues abiertos (`gh issue list --assignee <usuario> --state open`) y acordar
   con la persona cuál se trabaja.
6. Preparar la rama:
   ```bash
   git switch main
   git pull
   git switch -c <tipo>/<numero-issue>-<descripcion-corta>
   ```

### 14.4 Durante el turno

- Commits pequeños, uno por cambio lógico.
- Antes de cada commit:
  - `dotnet build` y `dotnet test` pasan.
  - `git config user.email` sigue siendo el del integrante del turno.
- **Mensaje de commit:** título y descripción, ambos obligatorios. El hook lo valida.
  ```
  <tipo>(<alcance>): <título en español, máximo 72 caracteres>

  <Descripción: qué cambia y por qué.>
  ```
  - Tipos: `feat`, `fix`, `test`, `refactor`, `docs`, `chore`, `ci`, `build`.
  - El alcance va en minúsculas, sin acentos.

### 14.5 Cierre de turno

1. Ejecutar las pruebas con cobertura (sección 11).
2. Subir la rama y abrir el PR asignando como revisor al siguiente integrante de la rotación
   de `equipo.md`:
   ```bash
   git push -u origin <rama>
   gh pr create --base main --reviewer <usuario-siguiente> \
     --title "<mismo formato que un commit>" \
     --body "<Qué cambia, por qué, cómo se probó y Closes #<numero-issue>>"
   ```
3. Limpiar la identidad, para que el siguiente turno empiece desde cero:
   ```bash
   git config --unset user.name
   git config --unset user.email
   ```
4. Dar a la persona un resumen: qué se hizo, el número del PR y quién lo revisa.

### 14.6 Revisión y merge

1. El revisor trabaja en su propio turno, después de configurar su identidad (14.3, pasos
   1–4).
2. Revisa el PR:
   ```bash
   gh pr checkout <numero>
   dotnet test
   gh pr review <numero> --approve --body "<observaciones>"
   # o, si hay cambios necesarios:
   gh pr review <numero> --request-changes --body "<cambios necesarios>"
   ```
3. Merge sin squash, para conservar la autoría de cada commit:
   ```bash
   gh pr merge <numero> --merge --delete-branch
   ```
   El issue se cierra automáticamente con `Closes #`.

### 14.7 Issues

- Cada caso de uso o tarea es un issue, asignado a un integrante siguiendo el orden de rotación
  de `equipo.md`.
- Claude Code crea o edita issues solo cuando la persona lo pide
  (`gh issue create --assignee <usuario>`).

---

## 15. Peticiones y consumo de otros módulos

**Peticiones:**

- Cuando un caso de uso necesita un dato, una acción o una notificación de otro módulo, Claude
  Code no inventa el contrato: propone uno, lo registra en `peticiones-modulos-enviadas.md` y
  avisa a la persona.
- Cuando otro equipo pide algo, se registra en `peticiones-modulos-recibidas.md`. Se implementa
  solo cuando el equipo la acepta, y entonces se crea su issue.
- Un contrato aceptado es obligatorio para ambos módulos. Cambiarlo requiere una nueva petición.

**Cliente de cada módulo consumido:**

- Una interfaz en `Application` (`I<Modulo>Cliente`) y su implementación en `Infrastructure`
  con un `HttpClient` tipado.
- La URL base y el tiempo de espera van en configuración (`Modulos:<Modulo>:Url` y
  `Modulos:<Modulo>:TimeoutSegundos`); la URL y las credenciales de la cuenta de servicio, en
  variables de entorno.
- Si el otro módulo no responde o falla, el handler regresa la falla `ServicioExterno`
  (sección 4).

**Trabajo sin depender de otros equipos:**

- No se espera a que el otro módulo exista. El cliente se programa contra el contrato de la
  petición (el propuesto mientras esté `Enviada`, el acordado cuando esté `Aceptada`). Si el
  contrato acordado cambia, el cliente y su simulador se ajustan.
- **En desarrollo y en el servidor**, mientras el módulo real no esté `Disponible`, su URL
  apunta a un simulador de WireMock con los mappings de `simuladores/<modulo>/`, que responden
  según el contrato. Cuando el módulo real está `Disponible`, solo cambia la URL en `.env` y se
  borra su simulador.
- **En las pruebas** nunca se llama a otro módulo ni a un simulador. La `WebApplicationFactory`
  reemplaza el `HttpMessageHandler` de cada cliente por uno falso (en `Helpers/`) que responde
  según el contrato, incluido el caso de falla que produce 503.

---

## 16. Entorno Windows

- Claude Code ejecuta los comandos en Git Bash; los comandos de este archivo están escritos para
  Git Bash.
- El repositorio vive fuera de carpetas sincronizadas con OneDrive, en una ruta sin espacios ni
  acentos (por ejemplo, `C:\dev\hospital\<modulo>`).
- `.gitattributes` incluye:
  ```
  * text=auto
  *.sh text eol=lf
  Dockerfile text eol=lf
  .githooks/* text eol=lf
  ```
- Docker Desktop con WSL2 debe estar encendido para usar Compose y correr las pruebas.
