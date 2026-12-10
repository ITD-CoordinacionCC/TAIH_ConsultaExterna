# Peticiones enviadas a otros módulos

Lo que **este módulo necesita** de otros módulos: endpoints de su API externa, notificaciones de
su socket o cuentas de servicio para consumirlos.

## Reglas

- Una sección por petición, con ID consecutivo: `ENV-001`, `ENV-002`, …
- Las credenciales de cuentas de servicio nunca se escriben aquí: se intercambian en privado y
  se guardan en `.env` y GitHub Secrets.
- El código que depende de una petición avanza con el contrato propuesto y un simulador
  (ver `CLAUDE.md`, sección 15); cuando la petición pasa a `Aceptada`, se ajusta al contrato
  acordado.

### Estados

| Estado | Significado |
|---|---|
| `Borrador` | Redactada, aún no enviada al otro equipo |
| `Enviada` | El otro equipo ya la recibió |
| `Aceptada` | El otro equipo aceptó; el contrato acordado está escrito abajo |
| `Rechazada` | El otro equipo no la hará; se anota el motivo |
| `Disponible` | El otro módulo ya la implementó y se puede consumir |

## Formato

Copiar esta plantilla para cada petición nueva:

```markdown
## ENV-000 · <título corto>

- **Módulo destino:**
- **Contacto del otro equipo:**
- **Issue que la origina:** #
- **Tipo:** Endpoint de API externa | Notificación del socket | Cuenta de servicio
- **Qué necesitamos y para qué:**
- **Contrato propuesto:**
  - Endpoint: método, ruta, request, response y códigos de error
  - Socket: nombre del mensaje y payload
- **Estado:** Borrador
- **Fecha de envío:**
- **Respuesta del otro equipo:**
- **Contrato acordado:**
```

---

<!-- Las peticiones van debajo de esta línea. -->
