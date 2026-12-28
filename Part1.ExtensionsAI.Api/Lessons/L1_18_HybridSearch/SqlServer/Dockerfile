# The official image has no full-text search, so add Microsoft's package for it.
FROM mcr.microsoft.com/mssql/server:2025-latest

USER root
ADD --chmod=644 https://packages.microsoft.com/config/ubuntu/24.04/mssql-server-2025.list /etc/apt/sources.list.d/mssql-server-2025.list
RUN apt-get update && ACCEPT_EULA=Y apt-get install -y --no-install-recommends mssql-server-fts
USER mssql
