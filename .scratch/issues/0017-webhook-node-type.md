---
title: "Webhook" object in Stage 5 example — real graph label or gap?
labels: [wayfinder:grilling]
status: closed
parent: 0000
---

## Question

IngestionPipeline.md's Stage 5 worked example lists `Webhook: CircleWebhookController` implementing the Payment Intent feature. No `Webhook` node type exists in the catalog.

## Resolution

Reuse `Controller` — CircleWebhookController receives HTTP and has routes like any other controller, no semantic distinction from other Controllers worth a new type. Fixed the worked example to `Controller: CircleWebhookController`, no catalog change.
