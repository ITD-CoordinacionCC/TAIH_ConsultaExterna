# Equipo del módulo

> Archivo propio de cada equipo; lo llenan los integrantes, no Claude Code.
> `CLAUDE.md` lo usa para configurar la identidad de cada turno y la rotación.

## Módulo

| Dato | Valor |
|---|---|
| Módulo | Consulta Externa |
| Requerimiento | `ModulosHospital/Consulta Externa.md` |
| Modo de trabajo | Turnos en una misma máquina |
| Prefijo de la solución (`{Modulo}`) | `ConsultaExterna` |
| Repositorio | `https://github.com/ITD-CoordinacionCC/TAIH_ConsultaExterna` |

## Integrantes

El email de commits es el `noreply` de GitHub de cada integrante (*Settings → Emails*). Con la
sesión ya iniciada en `gh`, también se puede obtener con:

```bash
gh auth switch --user <usuario>
gh api user --jq '"\(.id)+\(.login)@users.noreply.github.com"'
```

| Clave | Nombre completo | Usuario GitHub | Email de commits |
|---|---|---|---|
| I1 | Oswaldo Corral | OswaldoCorral | 206473673+OswaldoCorral@users.noreply.github.com |
| I2 | Alexia Mayorquin | AlexiaNoemi | 215099814+AlexiaNoemi@users.noreply.github.com |
| I3 | Andrea Rangel | andreara27 | 202687077+andreara27@users.noreply.github.com |
| I4 | Andrei León | AndreXgamerRex | 191071237+AndreXgamerRex@users.noreply.github.com |

Si un dato dice `PENDIENTE`, Claude Code no inicia el turno de ese integrante hasta que se
complete.

## Rotación

Orden para asignar issues y revisores: **I1 → I2 → I3 → I4 → I1 → …**

El revisor de un PR es el integrante que sigue en la rotación a quien lo abrió.
