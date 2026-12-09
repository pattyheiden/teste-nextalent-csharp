# Backend .NET

API inicial ASP.NET Core 10. Requer .NET 10 SDK.

```powershell
cd backend-dotnet
$env:ASPNETCORE_URLS='http://localhost:8082'
dotnet run --project src/NextTalent.Api
```

Health: `GET http://localhost:8082/health`. Nesta etapa o serviço não persiste dados nem implementa os fluxos de turma/perfil; isso será conectado ao banco definido para o backend C#.
# teste-nextalent-csharp
