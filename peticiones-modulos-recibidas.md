# Peticiones recibidas de otros módulos

Lo que **otros módulos necesitan** de este módulo: endpoints en la API externa
(`/api/externa/v1/...`), notificaciones del socket o cuentas de servicio.

## Reglas

- Una sección por petición, con ID consecutivo: `REC-001`, `REC-002`, …
- Solo se implementa lo que está `Aceptada`. Al aceptarla se crea su issue y se asigna según la
  rotación de `equipo.md`.
- La API externa expone únicamente los endpoints aceptados en este archivo.
- Las credenciales de las cuentas de servicio que se entregan a otros módulos nunca se escriben
  aquí.

### Estados

| Estado | Significado |
|---|---|
| `Recibida` | Llegó y aún no se analiza |
| `En análisis` | El equipo revisa si es viable y cómo sería el contrato |
| `Aceptada` | El equipo la hará; el contrato acordado está escrito abajo |
| `Rechazada` | No se hará; se anota el motivo |
| `Implementada` | Ya está en `main`; se anota el PR |

## Formato

Copiar esta plantilla para cada petición nueva:

```markdown
## REC-000 · <título corto>

- **Módulo solicitante:**
- **Contacto del otro equipo:**
- **Tipo:** Endpoint de API externa | Notificación del socket | Cuenta de servicio
- **Qué necesitan y para qué:**
- **Contrato propuesto por ellos:**
- **Estado:** Recibida
- **Fecha de recepción:**
- **Decisión del equipo y motivo:**
- **Contrato acordado:**
  - Endpoint: método, ruta, request, response y códigos de error
  - Socket: nombre del mensaje y payload
- **Issue:** #
- **PR:** #
```

---

<!-- Las peticiones van debajo de esta línea. -->
