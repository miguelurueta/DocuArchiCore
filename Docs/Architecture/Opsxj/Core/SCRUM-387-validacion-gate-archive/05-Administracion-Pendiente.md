# Activación administrativa pendiente

Esta guía prepara la operación; **no ejecuta** cambios de protección de rama ni
de visibilidad. Un administrador debe revisarla y autorizarla explícitamente
después de observar ejecuciones estables.

## 1. Verificar evidencia previa

```powershell
gh workflow run list --repo miguelurueta/DocuArchiCore --workflow "Multi Repo Backend Build"
gh pr checks <numero-pr> --repo miguelurueta/DocuArchiCore
```

Para varios PR de evidencia y de código, confirme que `Immutable validation gate`
está presente, termina en `success` y que su resumen no contiene un código
`OPSXJ_GATE_*` o `OPSXJ_PLAN_*` bloqueante.

## 2. Permisos mínimos

El workflow coordinador requiere únicamente:

```yaml
permissions:
  actions: read
  contents: read
```

El secreto `MULTIREPO_READ_TOKEN` requiere sólo lectura de contenidos en los siete
repositorios del manifest. No se debe conceder escritura por este gate ni cambiar
un repositorio a público para recuperar CI.

## 3. Preparar la protección (no aplicar sin autorización)

Cuando el responsable autorice el cambio, revisar primero la configuración actual:

```powershell
gh api repos/miguelurueta/DocuArchiCore/branches/main/protection
```

El cambio administrativo posterior debe añadir exactamente el contexto
`Immutable validation gate` a los checks requeridos de `main`, preservar los
checks ya aprobados y documentar el resultado en el ticket. Debe hacerse con un
comando/API revisado para la configuración actual del repositorio, no copiando a
ciegas una política antigua.

## 4. Migrar legacy

1. Identificar PR o archive con atestación schema 1.
2. Ejecutar una validación actual sobre el manifest y el `HEAD` funcional
   correcto para publicar schema 2.
3. Comprobar unidad, digest, perfiles, heads y checks en el resumen del gate.
4. Sólo entonces permitir la reutilización de evidencia o el archive.

No hay migración automática ni excepción de protección para artefactos legacy.
