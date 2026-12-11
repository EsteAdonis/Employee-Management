# Local Docker Implementation Plan

> **For agentic workers:** Use superpowers:executing-plans for inline execution.

**Goal:** Write the Docker configuration approved in the conversation.
**Architecture:** Compose runs the API and SQL Server; Angular runs locally.
**Tech Stack:** .NET 11, SQL Server 2025 Developer, Docker Compose.
**Spec:** The Dockerfile and Compose proposal accepted by the user on 2026-12-10.

## Constraints

- Preserve ports 5226 for the API and 4200 for the local Angular server.
- Publish SQL Server only on loopback port 14330; persist data in a named volume.
- Keep credentials in the existing Git-ignored root .env file.
- Do not change application code or initialize/import the database.
- Write files in the current checkout; no commit or branch changes are needed.

## Task 1: Configuration

- [x] Create Employee.WebApi/Dockerfile and Employee.WebApi/.dockerignore.
- [x] Create compose.yaml with the SQL readiness dependency.
- [x] Create .env with a generated local password without printing it.
- [x] Validate with docker compose config --quiet and confirm .env is ignored.
- [x] Attempt docker compose build api and report any environment limitation.

**Verification:** Compose validation and Git whitespace checks passed. The build
first encountered a Docker build-cache permission restriction. Retrying with
the required access reached Docker, but the Docker Desktop Linux engine pipe
was unavailable. Image build and container runtime behavior remain unverified.

## Review Focus

Check the build context, DLL name, environment override, escaped health-check
variable, loopback ports, and persistent volume. SQL readiness does not create
EmployeeManageDb or import its schema. Existing HTTPS redirection may warn in
this HTTP-only local setup. No application behavior is changed.
