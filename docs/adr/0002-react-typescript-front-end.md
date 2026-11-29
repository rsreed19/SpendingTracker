# 0002. React + TypeScript for the front end

Date: 2026-11-28 · Status: Accepted

## Context
A goal of the project is to learn TypeScript and a modern SPA framework. Angular and React
were both considered. Angular's DI, services and opinionated structure are closer to
ASP.NET Core; React has the larger job market and ecosystem.

## Decision
Use **React with TypeScript**, built with **Vite**, tested with **Vitest** and React Testing
Library. The API client will be generated from the OpenAPI document so types stay in sync
with the C# DTOs.

Reasons: some prior React experience lowers the starting cost within a 4-hour-a-week budget,
and React skills transfer widely.

## Consequences
- React is a library, not a framework, so we must pick routing, data fetching and forms
  ourselves. To keep scope small we will use React Router and TanStack Query, and avoid a
  global state library unless a real need appears.
- Vite + Vitest give fast feedback and share one config.
- Angular-specific skills (RxJS, DI) won't be practised here.
