# DomainTests — pruebas del dominio sin abrir Unity

Compila `Assets/_Project/Scripts/Domain/**` y `Assets/_Project/Scripts/Application/Events/**` (Core que es C# puro) como bibliotecas `netstandard2.1` (misma API que Unity 6) y ejecuta las pruebas de `Assets/Tests/EditMode/Domain/**` y `Assets/Tests/EditMode/Core/Events/**` con NUnit 3.

```bash
dotnet test tools/DomainTests/Tests/TupacAmaru.Domain.Tests.csproj
```

Requisito: .NET SDK 8. Lo usan los humanos para iterar rápido, los agentes de código (ver `AGENTS.md`) y la CI (`.github/workflows/domain-tests.yml`).
Las pruebas que necesiten Unity (Data, el resto de Core, Presentación) van en `Assets/Tests/EditMode/` **fuera** de `Domain/` y de `Core/Events/`, y solo corren en el Test Runner de Unity.
