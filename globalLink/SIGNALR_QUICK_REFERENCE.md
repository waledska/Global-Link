# SignalR Quick Reference for Frontend Team

## Current Configuration

**Base URL (ngrok):**
```
https://unceriferous-eda-nonseasonally.ngrok-free.dev
```

**ChatHub Endpoint:**
```
https://unceriferous-eda-nonseasonally.ngrok-free.dev/chatHub
```

> **⚠️ Important:** This ngrok URL may change when the tunnel restarts. Always check `appsettings.json` for the current `BaseUrl`.

---

## Quick Setup

### 1. Install SignalR Client

```bash
npm install @microsoft/signalr
```

### 2. Basic Connection Code

```javascript
import * as signalR from "@microsoft/signalr";

const BASE_URL = "https://unceriferous-eda-nonseasonally.ngrok-free.dev";
const token = "YOUR_JWT_TOKEN"; // Get from your auth system

const connection = new signalR.HubConnectionBuilder()
  .withUrl(`${BASE_URL}/chatHub`, {
    accessTokenFactory: () => token
  })
  .withAutomaticReconnect()
  .build();

await connection.start();
```

### 3. Listen for Messages

```javascript
connection.on("ReceiveMessage", (message) => {
  console.log("New message:", message);
});
```

### 4. Send Messages

```javascript
await connection.invoke("SendMessage", conversationId, messageContent);
```

---

## Available Methods

### Receive (Server → Client)

| Event | Parameters | Description |
|-------|-----------|-------------|
| `ReceiveMessage` | `message` | New message in conversation |
| `UserTyping` | `conversationId, userId` | User is typing |
| `MessageRead` | `conversationId, messageId, userId` | Message marked as read |

### Send (Client → Server)

| Method | Parameters | Description |
|--------|-----------|-------------|
| `SendMessage` | `conversationId, content` | Send a message |
| `SendTypingIndicator` | `conversationId` | Notify typing |
| `MarkMessageAsRead` | `conversationId, messageId` | Mark message as read |

---

## Environment Variable Setup

**Recommended approach:**

```javascript
// .env
VITE_API_BASE_URL=https://unceriferous-eda-nonseasonally.ngrok-free.dev

// config.js
export const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;

// signalr.js
const connection = new signalR.HubConnectionBuilder()
  .withUrl(`${API_BASE_URL}/chatHub`, {
    accessTokenFactory: () => getAuthToken()
  })
  .build();
```

---

## Common Issues

| Issue | Solution |
|-------|----------|
| Connection fails | Verify ngrok URL is correct and backend is running |
| 401 Unauthorized | Check JWT token is valid and not expired |
| Messages not received | Ensure you're listening to correct event names |
| Frequent disconnects | Check network stability and ngrok tunnel status |

---

## Full Documentation

For complete examples, error handling, and advanced configuration, see:
- [SIGNALR_FRONTEND_CONFIGURATION.md](./SIGNALR_FRONTEND_CONFIGURATION.md)

---

## Testing Connection

Quick test in browser console:

```javascript
const test = new signalR.HubConnectionBuilder()
  .withUrl("https://unceriferous-eda-nonseasonally.ngrok-free.dev/chatHub", {
    accessTokenFactory: () => "YOUR_TOKEN"
  })
  .build();

await test.start();
console.log("Connected:", test.state);
```

---

## REST API Base URL

Use the same base URL for all API calls:

```javascript
const response = await fetch(`${BASE_URL}/api/Chat/conversations`, {
  headers: {
    'Authorization': `Bearer ${token}`,
    'Content-Type': 'application/json'
  }
});
```
