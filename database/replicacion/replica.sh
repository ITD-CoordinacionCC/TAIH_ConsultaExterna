#!/usr/bin/env bash
# Arranca la réplica. Con el volumen vacío, la clona de la principal con pg_basebackup -R,
# que deja standby.signal y primary_conninfo para la replicación por streaming (hot standby).
set -euo pipefail

if [[ ! -s "$PGDATA/PG_VERSION" ]]; then
    mkdir -p "$PGDATA"
    chown postgres:postgres "$PGDATA"
    chmod 700 "$PGDATA"
    PGPASSWORD="$REPLICACION_CONTRASENA" gosu postgres pg_basebackup \
        --host="$PRINCIPAL_HOST" --username="$REPLICACION_USUARIO" --pgdata="$PGDATA" \
        --wal-method=stream --write-recovery-conf --checkpoint=fast
fi

exec docker-entrypoint.sh postgres
