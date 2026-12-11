#!/usr/bin/env bash
# Inicializa la principal la primera vez que arranca con el volumen vacío
# (docker-entrypoint-initdb.d). La réplica recibe todo por la replicación.
set -euo pipefail

ejecutar_sql() {
    psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" "$@"
}

# 1. Rol de replicación y su regla en pg_hba.conf.
bash /database/replicacion/principal.sh

# 2. Rol de la API, solo con permisos sobre los datos.
ejecutar_sql -v usuario="$DB_APP_USUARIO" -v contrasena="$DB_APP_CONTRASENA" -v base="$POSTGRES_DB" <<'SQL'
CREATE ROLE :"usuario" WITH LOGIN PASSWORD :'contrasena';
GRANT CONNECT ON DATABASE :"base" TO :"usuario";
GRANT USAGE ON SCHEMA public TO :"usuario";
ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO :"usuario";
ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT USAGE, SELECT ON SEQUENCES TO :"usuario";
SQL

# 3. Esquema: los scripts numerados, en orden.
for script in /database/scripts/*.sql; do
    ejecutar_sql -f "$script"
done

# 4. Usuarios iniciales: "usuario|Rol|Nombre completo|contraseña" separados por ';'.
#    Los médicos llevan además "|cédula profesional|Especialidad".
IFS=';' read -ra registros <<< "${USUARIOS_INICIALES:-}"
for registro in "${registros[@]}"; do
    [[ -n "$registro" ]] || continue
    IFS='|' read -r usuario rol nombre contrasena cedula especialidad <<< "$registro"
    ejecutar_sql -v usuario="$usuario" -v rol="$rol" -v nombre="$nombre" -v contrasena="$contrasena" <<'SQL'
INSERT INTO usuarios (nombre_usuario, contrasena_hash, nombre, rol)
VALUES (:'usuario', crypt(:'contrasena', gen_salt('bf', 10)), :'nombre', :'rol');
SQL
    if [[ "$rol" == "CE_MEDICO" ]]; then
        # Una especialidad que no existe deja especialidad_id en NULL y detiene la inicialización.
        ejecutar_sql -v usuario="$usuario" -v cedula="${cedula:-}" -v especialidad="${especialidad:-}" <<'SQL'
INSERT INTO medicos (usuario_id, cedula_profesional, especialidad_id)
VALUES (
    (SELECT id FROM usuarios WHERE nombre_usuario = :'usuario'),
    NULLIF(:'cedula', ''),
    (SELECT id FROM especialidades WHERE nombre = :'especialidad'));
SQL
    fi
done

# 5. Datos de demostración, solo en desarrollo y solo si se piden (DATOS_DEMO=true).
if [[ "${DATOS_DEMO:-false}" == "true" ]]; then
    ejecutar_sql -f /database/demo/datos-demo.sql
fi
