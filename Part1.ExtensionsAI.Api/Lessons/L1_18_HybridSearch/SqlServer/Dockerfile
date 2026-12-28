# Resmî imajda full-text search yoktur, bu yüzden Microsoft'un bunun için sunduğu paketi ekleyin.
FROM mcr.microsoft.com/mssql/server:2025-latest

USER root
ADD --chmod=644 https://packages.microsoft.com/config/ubuntu/24.04/mssql-server-2025.list /etc/apt/sources.list.d/mssql-server-2025.list
RUN apt-get update && ACCEPT_EULA=Y apt-get install -y --no-install-recommends mssql-server-fts
USER mssql
