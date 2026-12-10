#!/usr/bin/env bash
# Prepara la principal para la réplica: rol con permiso de replicación y su regla en
# pg_hba.conf con scram-sha-256. Lo ejecuta database/inicializar.sh.
set -euo pipefail

psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" \
    -v usuario="$REPLICACION_USUARIO" -v contrasena="$REPLICACION_CONTRASENA" <<'SQL'
CREATE ROLE :"usuario" WITH REPLICATION LOGIN PASSWORD :'contrasena';
SQL

echo "host replication ${REPLICACION_USUARIO} all scram-sha-256" >> "$PGDATA/pg_hba.conf"
