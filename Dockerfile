# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY ItemStats.sln ./
COPY ItemStats/ItemStats.csproj ItemStats/
COPY ItemStats/libs/ ItemStats/libs/

RUN dotnet restore ItemStats/ItemStats.csproj

COPY ItemStats/ ItemStats/

RUN dotnet build ItemStats/ItemStats.csproj \
    --configuration Release \
    --no-restore \
    --output /build

FROM scratch AS artifact

COPY --from=build /build/ItemStatsPlus.dll /ItemStatsPlus.dll
COPY --from=build /build/ItemStatsPlus.pdb /ItemStatsPlus.pdb
