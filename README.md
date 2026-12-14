# TAIH_ConsultaExterna

Módulo **Consulta Externa** del sistema Hospital: coordina las citas, la atención médica, el
diagnóstico, las recetas, las referencias y el envío de cada consulta al expediente clínico.
Tiene su propia API, su propia base de datos (principal y réplica) y su propia interfaz web.

- Casos de uso: [`docs/casos-de-uso.md`](docs/casos-de-uso.md)
- Peticiones a otros módulos: [`peticiones-modulos-enviadas.md`](peticiones-modulos-enviadas.md)
- Peticiones de otros módulos: [`peticiones-modulos-recibidas.md`](peticiones-modulos-recibidas.md)

## Requisitos

- .NET SDK 10.0.401 (fijado en `global.json`).
- Docker Desktop con WSL2, encendido.

## Estructura

| Carpeta | Contenido |
|---|---|
| `ConsultaExterna.Api` | Controllers (`api/interna`, `api/externa/v1` y `api/auth`), configuración y `Dockerfile` |
| `ConsultaExterna.Api.Application` | Commands y queries con MediatR, interfaces y `Resultado` |
| `ConsultaExterna.Api.Domain` | Entidades, enums, constantes y DTOs |
| `ConsultaExterna.Api.Infrastructure` | Conexiones de escritura y lectura, repositorios con Dapper y servicios |
| `ConsultaExterna.Web` | Interfaz con Razor Pages (MVVM) y `Dockerfile` |
| `ConsultaExterna.Api.Test`, `ConsultaExterna.Web.Test` | Pruebas con xUnit y `WebApplicationFactory` |
| `database` | Esquema numerado (`scripts/`), replicación (`replicacion/`) e inicialización de la principal |
| `simuladores` | Mappings de WireMock de cada módulo que aún no está disponible |

## Uso local

1. Copia `.env.example` como `.env` y llena cada valor. Las contraseñas no deben llevar `;` ni
   `|`. Los usuarios de `USUARIOS_INICIALES` se crean solo la primera vez, con el volumen vacío;
   los médicos llevan además su cédula profesional y su especialidad. Las especialidades y los
   consultorios los carga `database/scripts/003-catalogos.sql`. Con `DATOS_DEMO=true`, la base
   arranca además con datos de demostración (`database/demo/datos-demo.sql`): horarios de cada
   médico desde hace 7 días hasta dentro de 7, y citas de los seis pacientes vigentes del simulador
   de Trabajo Social con el primer médico. Hay consultas pasadas cerradas, con diagnósticos, nota
   de evolución, acciones preventivas, receta, estudios y referencias, para el historial y los
   indicadores. Hoy hay citas en todos los estados: en espera, en consulta (con su consulta abierta),
   atendida, agendada y cancelada. También hay citas agendadas para mañana y los días siguientes.
   Sirven solo para probar la interfaz en desarrollo. Con `COMPOSE_PROFILES=simuladores`
   se levantan también los simuladores de los otros módulos (ver [Otros módulos](#otros-módulos-y-simuladores)).
2. Publica y levanta los contenedores:

   ```bash
   dotnet publish ConsultaExterna.Api -c Release -o publish/ConsultaExterna.Api
   dotnet publish ConsultaExterna.Web -c Release -o publish/ConsultaExterna.Web
   docker compose up -d --build
   ```

| Servicio | Dirección por defecto |
|---|---|
| Web | http://localhost:5081 |
| API y Swagger | http://localhost:5080/swagger |
| Base principal | `127.0.0.1:5433` |
| Base réplica | `127.0.0.1:5434` |

Los puertos se cambian en `.env` para que varios módulos convivan en la misma máquina.
`docker compose down -v` borra también los volúmenes, y con ellos los datos.

## API

- `POST api/auth/token` emite el JWT de los usuarios del módulo y de las cuentas de servicio de
  otros módulos.
- El JWT sigue la configuración común del hospital: HS256 con la llave común (`JWT_LLAVE_FIRMA`),
  emisor `hospital-seguridad`, audiencia `hospital-api`, 60 minutos de vigencia y los claims
  `sub`, `modulo` y `rol`. Así, la API acepta los tokens de servicio que generan los demás módulos
  con esa misma llave.
- Roles: `CE_RECEPCION`, `CE_MEDICO` y `CE_JEFE_SERVICIO` para los usuarios del módulo, y
  `SERVICIO` para las cuentas de servicio de otros módulos.
- Las respuestas exitosas usan `{ "data": { "type", "attributes" } }`, y los errores,
  `{ "errors": [ "..." ] }`.
- Las fechas van en UTC con `Z`, y los valores de catálogo como texto en MAYÚSCULAS.
- Swagger publica dos documentos: `interna` y `externa-v1`.
- La API externa expone solo lo acordado en `peticiones-modulos-recibidas.md`, con el token de una
  cuenta de servicio:
  - Las citas de un paciente para Trabajo Social (REC-001), en
    `GET api/externa/v1/pacientes/{clavePaciente}/citas`.
  - Las solicitudes de cita de Piso Hospitalario (REC-003), en `POST api/externa/v1/solicitudes-cita`
    y `GET api/externa/v1/solicitudes-cita/{folio}`. Su `fechaCita` va en hora local y sin zona.
- El socket de disponibilidad (SignalR) está en `/hubs/disponibilidad`. Exige el token de un
  usuario del módulo en el parámetro `access_token` del query string o en el encabezado
  `Authorization`, y solo emite `DisponibilidadAgendaCambiada`.
- La Web expone el mismo hub en su propia ruta `/hubs/disponibilidad` con un proxy (YARP), solo
  para recepción, y agrega el token de la sesión en el encabezado. Así el JavaScript de la página
  nunca ve el token, la `Content-Security-Policy` sigue en `'self'` y la API no necesita CORS. El
  cliente de SignalR para el navegador (`@microsoft/signalr` 10.0.11) se sirve desde
  `wwwroot/lib/microsoft-signalr`.
- La fecha y las horas de los horarios son del reloj local del hospital, cuya zona se configura
  en `Hospital:ZonaHoraria` (`America/Monterrey`). La Web tiene la misma clave en su
  `appsettings.json`, para abrir la agenda del médico en la fecha de hoy y mostrar las llegadas en
  hora local, porque la API manda la hora de llegada en UTC.

## Otros módulos y simuladores

Consulta Externa consume las API externas de otros módulos según los contratos de
`peticiones-modulos-enviadas.md`. Cada módulo se configura en `Modulos:<Modulo>`:

| Módulo | Petición | Variables de `.env` | Simulador |
|---|---|---|---|
| Trabajo Social | ENV-001, ENV-002 | `TRABAJO_SOCIAL_URL` | `simuladores/trabajo-social` |
| Farmacia | ENV-004 | `FARMACIA_URL` | `simuladores/farmacia` |
| Expediente Clínico | ENV-003 | `EXPEDIENTE_URL` | `simuladores/expediente` |
| Imagenología | ENV-006, ENV-007 | `IMAGENOLOGIA_URL` | `simuladores/imagenologia` |
| Quirófano | ENV-008 | `QUIROFANO_URL` | `simuladores/quirofano` |
| Piso Hospitalario | ENV-009 | `PISO_HOSPITALARIO_URL` | `simuladores/piso-hospitalario` |
| Urgencias | ENV-010 | `URGENCIAS_URL` | `simuladores/urgencias` |

- El tiempo de espera va en `appsettings.json` (`Modulos:<Modulo>:TimeoutSegundos`); la URL, solo
  en variables de entorno.
- Cada solicitud lleva un token de servicio que genera la propia API con la llave común del
  hospital: `sub` `consulta-externa`, `modulo` `CE` y `rol` `SERVICIO`.
- Si el otro módulo no responde, falla, se pasa del tiempo de espera o regresa un cuerpo que no
  sigue el contrato, la API responde 503. La excepción es la existencia de un medicamento (FAR-2):
  si Farmacia no la informa, la búsqueda sigue y esa existencia queda como no disponible. Y si
  Expediente Clínico rechaza la nota porque el paciente no tiene expediente (404) o está registrado
  como fallecido (409), el cierre de la consulta responde 400 con ese motivo.
- Mientras un módulo no esté disponible, su URL apunta a un simulador de WireMock
  (`wiremock/wiremock:3.13.2`) que responde según el contrato. Los simuladores se levantan con
  `COMPOSE_PROFILES=simuladores` en `.env`. Cuando el módulo real esté disponible, solo cambia su
  URL en `.env` y se borra su simulador.
- El simulador de Trabajo Social (`http://simulador-trabajo-social:8080/`) conoce a estos
  pacientes, que se buscan por su CURP o por su clave: `PEGJ800101HDGRRN09`
  (`019b0a3c-5d2e-7f10-8a4b-3c2d1e0f9a87`), con vigencia, y `LOXA750315MDGPXN04`
  (`019b0a3c-6a11-7c22-9b3d-4e5f60718293`), sin vigencia. Los cinco vigentes de los datos de
  demostración están en `paciente-demo-*.json`: `SORM920415MDGTMR05`, `HELR650923HDGRNB02`,
  `MADL011202MDGRZCA3`, `CAOL580330HDGSRS01` y `REMS870719MDGYNF04`. Cualquier otro responde 404.
- El simulador de Farmacia (`http://simulador-farmacia:8080/`) encuentra Paracetamol (al buscar
  un texto que contenga "parac"), con existencia, y Metformina ("metf"), sin existencia. Cualquier
  otra búsqueda regresa una lista vacía. Sigue el JSON que Farmacia implementó (ENV-004). Para usar
  Farmacia real en la misma máquina, `FARMACIA_URL=http://host.docker.internal:5109/` en `.env`.
- El simulador de Expediente Clínico (`http://simulador-expediente:8080/`) acepta toda nota de
  Consulta Externa con el contrato acordado de ENV-003 y responde 201 con el folio
  `EXP-<folioReferencia>`.
- El simulador de Imagenología (`http://simulador-imagenologia:8080/`) acepta toda solicitud de
  estudio de Consulta Externa como la API que implementó Imagenología (ENV-006) y responde 201 con
  un folio `IMG-SOL-` de seis dígitos al azar. Al consultar cualquier folio (ENV-007) responde que
  el estudio está informado, con un informe de ejemplo. Para usar Imagenología real en la misma
  máquina, `IMAGENOLOGIA_URL=http://host.docker.internal:5027/` en `.env`.
- El simulador de Quirófano (`http://simulador-quirofano:8080/`) sigue el contrato acordado de
  ENV-008: publica un catálogo de dos procedimientos (`PRC-001` y `PRC-002`) y acepta toda solicitud
  de cirugía de Consulta Externa con un folio `QX-SOL-` de seis dígitos al azar. Para probar con el
  módulo real corriendo en la misma máquina, `QUIROFANO_URL=http://host.docker.internal:<puerto de
  su API>/`; Quirófano acepta el token de Consulta Externa si su `.env` tiene la misma llave común.
- El simulador de Piso Hospitalario (`http://simulador-piso-hospitalario:8080/`) acepta toda
  referencia con el contrato propuesto de ENV-009, y el de Trabajo Social toda canalización con el
  de ENV-002; responden 201 con un folio `PH-SOL-` o `TS-CAN-` de seis dígitos al azar. El de Urgencias
  (`http://simulador-urgencias:8080/`) acepta toda referencia con el contrato acordado de ENV-010 y
  responde 201 con un folio `URG-REF-` en `data.attributes`, como el módulo real. Para probar
  con Urgencias corriendo en la misma máquina, `URGENCIAS_URL=http://host.docker.internal:<puerto de
  su nginx>/`, con la llave común en su `Jwt__SigningKey`.
- Las pruebas nunca llaman a otro módulo ni a un simulador: la `WebApplicationFactory` reemplaza
  el handler de cada cliente por uno falso (`TrabajoSocialFalso.cs`, `FarmaciaFalso.cs`,
  `ExpedienteFalso.cs`, `ImagenologiaFalso.cs`, `QuirofanoFalso.cs` y `ReferenciasFalso.cs`, en
  `ConsultaExterna.Api.Test/Helpers/`) que responde según el contrato, incluidas las fallas.

## Pruebas

Las pruebas crean desde cero sus propias bases en un PostgreSQL 18 que indica la variable
`PRUEBAS_DB`; nunca usan la base de desarrollo. Por ejemplo, con un contenedor solo para pruebas:

```bash
docker run -d --name consultaexterna-pruebas-pg -e POSTGRES_HOST_AUTH_METHOD=trust \
  -p 127.0.0.1:55432:5432 postgres:18
export PRUEBAS_DB="Host=127.0.0.1;Port=55432;Username=postgres;Database=postgres"
dotnet test -c Release /p:CollectCoverage=true /p:CoverletOutputFormat=opencover \
  /p:Threshold=80 /p:ThresholdType=branch /p:ThresholdStat=total
```

En Git Bash, antepón `MSYS_NO_PATHCONV=1` al `dotnet test` para que no convierta `/p:` en una ruta.

## CI/CD

| Workflow | Cuándo corre | Qué hace |
|---|---|---|
| `.github/workflows/actions.yaml` (CI) | Pull requests y push a `main` | Restaura (falla con paquetes vulnerables), compila, crea la base de pruebas y corre las pruebas con cobertura (mínimo 80 % de branches) |
| `.github/workflows/actionsvariables.yaml` (CD) | Push a `main` y ejecución manual | Publica la API y la Web y las despliega por SSH con `docker compose up -d --build` |

El despliegue se omite mientras no exista la variable `DEPLOY_HOST`. Se configura en
*Settings → Secrets and variables → Actions*:

- **Variables:** `DEPLOY_HOST`, `DEPLOY_PORT`, `DEPLOY_USER`, `DEPLOY_PATH`, `API_PUERTO`,
  `WEB_PUERTO`, `DB_PRINCIPAL_PUERTO`, `DB_REPLICA_PUERTO`, `COMPOSE_PROFILES`,
  `TRABAJO_SOCIAL_URL`, `FARMACIA_URL`, `EXPEDIENTE_URL`, `IMAGENOLOGIA_URL`, `QUIROFANO_URL`,
  `PISO_HOSPITALARIO_URL` y `URGENCIAS_URL`.
- **Secrets:** `DEPLOY_SSH_KEY`, `DEPLOY_KNOWN_HOSTS`, `POSTGRES_DB`, `POSTGRES_USER`,
  `POSTGRES_PASSWORD`, `DB_APP_USUARIO`, `DB_APP_CONTRASENA`, `REPLICACION_USUARIO`,
  `REPLICACION_CONTRASENA`, `JWT_LLAVE_FIRMA` y `USUARIOS_INICIALES`.

La Web escucha en HTTP dentro de su contenedor. Su cookie de sesión es `Secure`, así que fuera de
`localhost` necesita HTTPS delante, por ejemplo un proxy del servidor.
