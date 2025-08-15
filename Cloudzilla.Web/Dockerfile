FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /app

COPY . .

RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

WORKDIR /app

COPY --from=build /app/out .

ENV APP_MESSAGE="Hello from Dockerfile!"

CMD ["dotnet", "Cloudzilla.Web.dll"]