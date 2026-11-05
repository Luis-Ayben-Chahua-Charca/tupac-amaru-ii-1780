# DomainTests — pruebas del dominio sin abrir Unity

Compila `Assets/_Project/Scripts/Domain/**` y `Assets/_Project/Scripts/Application/Events/**` y `Application/Selection/**` (Core que es C# puro) como bibliotecas `netstandard2.1` (misma API que Unity 6) y ejecuta las pruebas de `Assets/Tests/EditMode/Domain/**` y `Assets/Tests/EditMode/Core/Events/**` y `Core/Selection/**` con NUnit 3. También enlaza `Assets/_Project/Scripts/Presentation/Layout/**` (geometría de la vista en C# puro: sin `UnityEngine`) con sus pruebas de `Assets/Tests/EditMode/Presentation/Layout/**`.

```bash
dotnet test tools/DomainTests/Tests/TupacAmaru.Domain.Tests.csproj
```

Requisito: .NET SDK 8. Lo usan los humanos para iterar rápido, los agentes de código (ver `AGENTS.md`) y la CI (`.github/workflows/domain-tests.yml`).
Las pruebas que necesiten Unity (Data, el resto de Core, Presentación) van en `Assets/Tests/EditMode/` **fuera** de `Domain/`, `Core/Events/`, `Core/Selection/` y `Presentation/Layout/`, y solo corren en el Test Runner de Unity.
