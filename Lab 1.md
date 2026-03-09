# SDaD_2026

# 🧪 Laboratory Work 1: Designing a Messaging System
**Variant 5 — Read Receipts & Typing Indicators**

## 🎯 Goal
Design a minimal messenger system with a focus on real-time communication, specifically handling "User is typing..." indicators and "Seen by..." read receipts.

---

## 🧱 Part 1 — Component Diagram

The architecture separates standard persistent operations (sending messages, loading history) from high-frequency, ephemeral real-time events (typing indicators, read receipts).

```mermaid
graph TD
  Client[Client Web/Mobile]
  
  subgraph API Layer
    REST_API[REST API Gateway]
    WS_Server[WebSocket Server]
  end
  
  subgraph Services Layer
    MsgService[Message Service]
    StatusService[Presence & Status Service]
  end
  
  subgraph Data Layer
    DB[(Messages Database)]
    Redis[(Redis Pub/Sub)]
  end

  %% HTTP interactions for persistence
  Client -->|HTTP POST/GET| REST_API
  REST_API --> MsgService
  MsgService --> DB
  
  %% WebSocket interactions for real-time
  Client <-->|WebSocket| WS_Server
  WS_Server <--> StatusService
  
  %% Cross-communication
  MsgService -->|Publish new message event| Redis
  StatusService <-->|Publish/Subscribe to typing & read events| Redis
  WS_Server <-->|Listen to events| Redis
```

**Component Responsibilities:**
* **WebSocket Server:** Maintains persistent connections with active clients for low-latency bidirectional communication.
* **REST API:** Handles standard CRUD operations like fetching message history or sending a message (fallback if WS is down).
* **Presence & Status Service:** Manages who is online and routes ephemeral statuses (typing, read).
* **Redis Pub/Sub:** Acts as a high-speed message broker to route real-time events between different instances of the WebSocket server.
* **Messages Database:** Persistent storage (e.g., PostgreSQL) for actual message content and final statuses.

---

## 🔁 Part 2 — Sequence Diagram

**Scenario:** User A starts typing, sends a message, and User B receives and reads it.

```mermaid
sequenceDiagram
  participant A as User A
  participant WS as WebSocket Server
  participant API as REST API
  participant DB as Database
  participant Broker as Redis Pub/Sub
  participant B as User B

  Note over A, B: Phase 1: Typing Indicator (Ephemeral)
  A->>WS: Emit "typing" (chat_id)
  WS->>Broker: Publish "typing" event
  Broker->>WS: Route to User B's connection
  WS->>B: Push "User A is typing..."

  Note over A, B: Phase 2: Message Delivery
  A->>API: POST /messages
  API->>DB: Save message (status: Sent)
  API->>Broker: Publish "new_message" event
  API-->>A: 200 OK (msg_id)
  Broker->>WS: Route new message
  WS->>B: Push message payload
  WS->>A: Push "Delivered" status

  Note over A, B: Phase 3: Read Receipt
  B->>WS: Emit "message_read" (msg_id)
  WS->>Broker: Publish "read" event
  Broker->>WS: Route to User A's connection
  WS->>A: Push "Read" receipt
  WS->>DB: Async Update message status to "Read"
```

---

## 🔄 Part 3 — State Diagram

**Object:** `Message`  
This diagram describes the lifecycle of a message, emphasizing the delivery and read statuses.

```mermaid
stateDiagram-v2
  [*] --> Created: User composes message
  
  Created --> Sent: Saved in DB
  Created --> Failed: Network/Server error
  
  Failed --> Sent: Automatic Retry
  
  Sent --> Delivered: Pushed to recipient via WS
  
  Delivered --> Read: Recipient opens chat window
  
  Read --> [*]
```

---

## 📚 Part 4 — ADR (Architecture Decision Record)

# ADR-001: Handling High-Frequency Real-Time Events (Typing Indicators)

## Status
Accepted

## Context
The system needs to support real-time features like "User is typing..." indicators. These events are generated at a very high frequency (e.g., every few seconds while a user types). Saving every keystroke or typing event into a persistent relational database would cause unnecessary disk I/O, database locks, and performance degradation. Furthermore, typing indicators are ephemeral—they lose their value entirely after a few seconds and do not need to be audited or restored from backups.

## Decision
1.  **Transport Protocol:** Use **WebSockets** for bidirectional, low-latency communication to deliver real-time events.
2.  **Storage & Routing:** Do not persist "typing" events in the main database. Route them exclusively in-memory using **Redis Pub/Sub**.
3.  **Client Throttling:** Clients must implement throttling/debouncing (e.g., emitting a "typing" event no more than once every 3 seconds) to prevent flooding the server.

## Alternatives Considered
* **HTTP Polling:** Clients request updates every few seconds. *Rejected* because it creates massive HTTP connection overhead and introduces latency.
* **Persisting to DB:** Updating a "is_typing" flag in the database. *Rejected* due to rapid, unnecessary writes that don't provide long-term business value.

## Consequences
**Positives (+):**
* Extremely low latency for UI updates, providing a smooth user experience.
* Protects the main relational database from unnecessary write loads, preserving capacity for actual message storage.
* The system can scale horizontally easily (Redis can route events across multiple WebSocket server instances).

**Negatives (-):**
* Increases infrastructure complexity (requires maintaining stateful WebSocket connections and a Redis cluster).
* If a WebSocket connection drops briefly, the typing indicator might "stick" on the recipient's screen. (Mitigation: Clients will clear the typing indicator automatically if no new event is received within 5 seconds).
