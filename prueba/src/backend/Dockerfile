FROM mcr.microsoft.com/dotnet/sdk:10.0.404 AS build
WORKDIR /work
COPY src/backend/Northgate.Api/Northgate.Api.csproj src/backend/Northgate.Api/packages.lock.json src/backend/Northgate.Api/
COPY src/backend/Northgate.Domain/Northgate.Domain.csproj src/backend/Northgate.Domain/
COPY src/backend/Northgate.Application/Northgate.Application.csproj src/backend/Northgate.Application/
COPY src/backend/Northgate.Infrastructure/Northgate.Infrastructure.csproj src/backend/Northgate.Infrastructure/packages.lock.json src/backend/Northgate.Infrastructure/
RUN dotnet restore src/backend/Northgate.Api --locked-mode
COPY src/backend/ src/backend/
RUN dotnet publish src/backend/Northgate.Api -c Release --no-restore -o /out

FROM build AS test
COPY tests/Northgate.Api.Tests/ tests/Northgate.Api.Tests/
RUN dotnet restore tests/Northgate.Api.Tests --locked-mode
CMD ["dotnet", "test", "tests/Northgate.Api.Tests", "--no-restore", "--nologo"]

FROM mcr.microsoft.com/dotnet/aspnet:10.0.15 AS runtime
WORKDIR /app
COPY --from=build /out/ .
RUN mkdir /data && chown app:app /data
USER app
ENV ASPNETCORE_HTTP_PORTS=8080 Database__Path=/data/northgate.db
EXPOSE 8080
ENTRYPOINT ["dotnet", "Northgate.Api.dll"]
