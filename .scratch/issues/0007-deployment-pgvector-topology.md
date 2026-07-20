---
title: Deployment.md — document the reduced-footprint pgvector topology from ADR 0006?
labels: [wayfinder:grilling]
status: closed
parent: 0000
blocked_by: [0006]
---

## Question

ADR 0006 sanctions a Postgres+pgvector+Neo4j reduced-footprint deployment for small/on-prem cases, but Deployment.md's topology diagram and environments section list only the full six-store stack (with Qdrant). Should Deployment.md document this reduced-footprint topology explicitly?

## Resolution

Added. Deployment.md's Environments section gains "On-prem / small (reduced-footprint)": drops Qdrant/OpenSearch/RabbitMQ, semantic search via pgvector inside Postgres, keyword via Postgres full-text, synchronous/in-process ingestion instead of message bus. Neo4j stays mandatory in every topology. Cross-references DataModel.md's fixed-at-deployment-time framing from [[0006-vector-store-choice-fixed-or-switchable]].
