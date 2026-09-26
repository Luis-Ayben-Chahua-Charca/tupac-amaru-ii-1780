# DomainTests — pruebas del dominio sin abrir Unity

Compila `Assets/_Project/Scripts/Domain/**` como biblioteca `netstandard2.1` (misma API que Unity 6) y ejecuta las pruebas de `Assets/Tests/EditMode/Domain/**` con NUnit 3.

```bash
dotnet test tools/DomainTests/Tests/TupacAmaru.Domain.Tests.csproj
```

Requisito: .NET SDK 8. Lo usan los humanos para iterar rápido, los agentes de código (ver `AGENTS.md`) y la CI (`.github/workflows/domain-tests.yml`).
Las pruebas que necesiten Unity (Data, Core, Presentación) van en `Assets/Tests/EditMode/` **fuera** de la subcarpeta `Domain/` y solo corren en el Test Runner de Unity.
