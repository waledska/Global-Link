# SignalR Frontend Configuration Guide

## Overview
This document provides the frontend team with the necessary configuration to connect to the GlobalLink SignalR ChatHub using the ngrok-hosted backend.

## Base URL Configuration

The backend is currently hosted via ngrok at:
```
https://unceriferous-eda-nonseasonally.ngrok-free.dev
```

**Note:** This URL is configured in `appsettings.json` under the `BaseUrl` property and may change when ngrok is restarted.

## SignalR Hub Endpoint

The ChatHub is available at:
```
/chatHub
```

Full URL:
```
https://unceriferous-eda-nonseasonally.ngrok-free.dev/chatHub
```

## Frontend Implementation

### JavaScript/TypeScript Example

```javascript
// Import SignalR
import * as signalR from "@microsoft/signalr";

// Configuration
const BASE_URL = "https://unceriferous-eda-nonseasonally.ngrok-free.dev";
const HUB_PATH = "/chatHub";

// Get JWT token (from your auth system)
const token = localStorage.getItem('authToken'); // or however you store it

// Create connection
const connection = new signalR.HubConnectionBuilder()
  .withUrl(`${BASE_URL}${HUB_PATH}`, {
    accessTokenFactory: () => token  // JWT token for authentication
  })
  .withAutomaticReconnect() // Automatically reconnect on disconnect
  .configureLogging(signalR.LogLevel.Information)
  .build();

// Start connection
async function startConnection() {
  try {
    await connection.start();
    console.log("SignalR Connected!");
  } catch (err) {
    console.error("SignalR Connection Error:", err);
    setTimeout(startConnection, 5000); // Retry after 5 seconds
  }
}

// Handle connection close
connection.onclose(async () => {
  console.log("SignalR Disconnected. Attempting to reconnect...");
  await startConnection();
});

// Start the connection
startConnection();
```

### Environment-Based Configuration (Recommended)

For better maintainability, use environment variables:

```javascript
// .env file
VITE_API_BASE_URL=https://unceriferous-eda-nonseasonally.ngrok-free.dev
// or for React
REACT_APP_API_BASE_URL=https://unceriferous-eda-nonseasonally.ngrok-free.dev
```

```javascript
// config.js
export const config = {
  baseUrl: import.meta.env.VITE_API_BASE_URL || 
           process.env.REACT_APP_API_BASE_URL ||
           'http://localhost:7101', // fallback for local development
  hubPath: '/chatHub'
};

// signalr-service.js
import * as signalR from "@microsoft/signalr";
import { config } from './config';

const connection = new signalR.HubConnectionBuilder()
  .withUrl(`${config.baseUrl}${config.hubPath}`, {
    accessTokenFactory: () => localStorage.getItem('authToken')
  })
  .withAutomaticReconnect()
  .build();

export default connection;
```

## Available SignalR Methods

Based on the backend implementation, the ChatHub supports the following methods:

### Server-to-Client Methods (Listen for these)

```javascript
// Receive new message
connection.on("ReceiveMessage", (message) => {
  console.log("New message:", message);
  // message structure: { id, conversationId, senderId, content, timestamp, ... }
});

// Receive typing indicator
connection.on("UserTyping", (conversationId, userId) => {
  console.log(`User ${userId} is typing in conversation ${conversationId}`);
});

// Receive message read notification
connection.on("MessageRead", (conversationId, messageId, userId) => {
  console.log(`Message ${messageId} read by user ${userId}`);
});
```

### Client-to-Server Methods (Invoke these)

```javascript
// Send a message
await connection.invoke("SendMessage", conversationId, messageContent);

// Send typing indicator
await connection.invoke("SendTypingIndicator", conversationId);

// Mark message as read
await connection.invoke("MarkMessageAsRead", conversationId, messageId);
```

## Complete Example with Error Handling

```javascript
import * as signalR from "@microsoft/signalr";

class ChatService {
  constructor(baseUrl, token) {
    this.baseUrl = baseUrl;
    this.token = token;
    this.connection = null;
    this.isConnected = false;
  }

  async initialize() {
    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(`${this.baseUrl}/chatHub`, {
        accessTokenFactory: () => this.token,
        skipNegotiation: false,
        transport: signalR.HttpTransportType.WebSockets | 
                   signalR.HttpTransportType.ServerSentEvents |
                   signalR.HttpTransportType.LongPolling
      })
      .withAutomaticReconnect({
        nextRetryDelayInMilliseconds: retryContext => {
          if (retryContext.elapsedMilliseconds < 60000) {
            return Math.random() * 10000; // Random delay up to 10 seconds
          } else {
            return null; // Stop reconnecting after 1 minute
          }
        }
      })
      .configureLogging(signalR.LogLevel.Information)
      .build();

    // Set up event handlers
    this.setupEventHandlers();

    // Start connection
    await this.start();
  }

  setupEventHandlers() {
    this.connection.on("ReceiveMessage", (message) => {
      this.onMessageReceived(message);
    });

    this.connection.on("UserTyping", (conversationId, userId) => {
      this.onUserTyping(conversationId, userId);
    });

    this.connection.on("MessageRead", (conversationId, messageId, userId) => {
      this.onMessageRead(conversationId, messageId, userId);
    });

    this.connection.onreconnecting((error) => {
      console.warn("SignalR reconnecting...", error);
      this.isConnected = false;
    });

    this.connection.onreconnected((connectionId) => {
      console.log("SignalR reconnected!", connectionId);
      this.isConnected = true;
    });

    this.connection.onclose((error) => {
      console.error("SignalR connection closed", error);
      this.isConnected = false;
    });
  }

  async start() {
    try {
      await this.connection.start();
      this.isConnected = true;
      console.log("SignalR Connected!");
    } catch (err) {
      console.error("Failed to start SignalR connection:", err);
      this.isConnected = false;
      throw err;
    }
  }

  async sendMessage(conversationId, content) {
    if (!this.isConnected) {
      throw new Error("Not connected to chat server");
    }
    
    try {
      await this.connection.invoke("SendMessage", conversationId, content);
    } catch (err) {
      console.error("Error sending message:", err);
      throw err;
    }
  }

  async sendTypingIndicator(conversationId) {
    if (!this.isConnected) return;
    
    try {
      await this.connection.invoke("SendTypingIndicator", conversationId);
    } catch (err) {
      console.error("Error sending typing indicator:", err);
    }
  }

  async markMessageAsRead(conversationId, messageId) {
    if (!this.isConnected) return;
    
    try {
      await this.connection.invoke("MarkMessageAsRead", conversationId, messageId);
    } catch (err) {
      console.error("Error marking message as read:", err);
    }
  }

  // Override these methods in your implementation
  onMessageReceived(message) {
    console.log("Message received:", message);
  }

  onUserTyping(conversationId, userId) {
    console.log("User typing:", conversationId, userId);
  }

  onMessageRead(conversationId, messageId, userId) {
    console.log("Message read:", conversationId, messageId, userId);
  }

  async disconnect() {
    if (this.connection) {
      await this.connection.stop();
      this.isConnected = false;
    }
  }
}

// Usage
const chatService = new ChatService(
  "https://unceriferous-eda-nonseasonally.ngrok-free.dev",
  "your-jwt-token-here"
);

await chatService.initialize();
```

## Important Notes

### 1. CORS Configuration
The backend is configured to allow all origins (`AllowedHosts: "*"`), so CORS should not be an issue.

### 2. Authentication
- All SignalR connections require JWT authentication
- Pass the token via `accessTokenFactory` in the connection options
- The token should be the same one used for REST API calls

### 3. ngrok Considerations
- The ngrok URL may change when the tunnel is restarted
- Always check `appsettings.json` for the current `BaseUrl`
- Consider setting up a static ngrok domain for production use

### 4. Transport Fallback
The connection will automatically try:
1. WebSockets (preferred)
2. Server-Sent Events
3. Long Polling (fallback)

### 5. Connection State Management
Always check `connection.state` before invoking methods:
```javascript
if (connection.state === signalR.HubConnectionState.Connected) {
  await connection.invoke("SendMessage", conversationId, content);
}
```

## Testing the Connection

You can test the SignalR connection using the browser console:

```javascript
// Test connection
const testConnection = new signalR.HubConnectionBuilder()
  .withUrl("https://unceriferous-eda-nonseasonally.ngrok-free.dev/chatHub", {
    accessTokenFactory: () => "YOUR_JWT_TOKEN_HERE"
  })
  .build();

testConnection.on("ReceiveMessage", (msg) => console.log("Received:", msg));

await testConnection.start();
console.log("Connected! State:", testConnection.state);
```

## Troubleshooting

### Connection Fails
1. Verify the ngrok URL is correct and accessible
2. Check that your JWT token is valid
3. Ensure the backend is running (`dotnet run`)
4. Check browser console for CORS or authentication errors

### Messages Not Received
1. Verify you're listening to the correct event names
2. Check that you're in the correct conversation
3. Ensure the connection is in "Connected" state

### Frequent Disconnections
1. Check network stability
2. Verify ngrok tunnel is stable
3. Consider implementing custom reconnection logic

## API Endpoints

For REST API calls (non-SignalR), use the same base URL:

```javascript
// Example: Get conversations
const response = await fetch(
  `${BASE_URL}/api/Chat/conversations`,
  {
    headers: {
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json'
    }
  }
);
```

## Contact

If you encounter any issues or need clarification, please contact the backend team.
