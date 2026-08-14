# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY BetterLog.sln ./
COPY BetterLog/BetterLog.csproj BetterLog/
COPY BetterLog/libs/ BetterLog/libs/

RUN dotnet restore BetterLog/BetterLog.csproj

COPY BetterLog/ BetterLog/

RUN dotnet build BetterLog/BetterLog.csproj \
    --configuration Release \
    --no-restore \
    --output /build

FROM scratch AS artifact

COPY --from=build /build/BetterLog.dll /BetterLog.dll
COPY --from=build /build/BetterLog.pdb /BetterLog.pdb
