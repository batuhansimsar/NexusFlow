# NexusFlow - Professional Team Collaboration Chat

[![.NET](https://img.shields.io/badge/.NET-8.0-purple)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-blue)](https://www.postgresql.org/)
[![Redis](https://img.shields.io/badge/Redis-7-red)](https://redis.io/)
[![SignalR](https://img.shields.io/badge/SignalR-Real--time-green)](https://dotnet.microsoft.com/apps/aspnet/signalr)

A Slack/Discord-inspired team collaboration platform built with **Clean Architecture**, **CQRS**, **SignalR**, and enterprise-grade features. Perfect for showcasing advanced .NET skills in interviews!

## 🎯 Features

### Core Features
- ✅ **Real-time messaging** with SignalR
- ✅ **JWT Authentication** with refresh tokens
- ✅ **Online/Offline status** tracking
- ✅ **Typing indicators** ("X is typing...")
- ✅ **Read receipts** (double checkmark)
- ✅ **File sharing** with MinIO (S3-compatible)
- ✅ **Message pagination** (infinite scroll)
- ✅ **Rooms & Channels** (Private DM, Group, Public)

### Architecture Highlights
- 🏗️ **Clean Architecture** (Domain, Application, Infrastructure, API)
- 📦 **CQRS Pattern** with MediatR
- 🔄 **SignalR + Redis Backplane** (horizontal scaling)
- 🔐 **BCrypt password hashing**
- 🗄️ **PostgreSQL** with EF Core
- 📁 **MinIO** for file storage
- 🎨 **AutoMapper** for DTO mapping

## 🚀 Quick Start

### Prerequisites
- .NET 8.0 SDK
- Docker Desktop

### 1. Start Infrastructure Services

```bash
docker-compose up -d
```

This starts:
- **PostgreSQL** on `localhost:5432`
- **Redis** on `localhost:6379`
- **MinIO** on `localhost:9000` (Console: `localhost:9001`)

### 2. Apply Database Migrations

```bash
dotnet ef migrations add InitialCreate --project src/NexusFlow.Infrastructure --startup-project src/NexusFlow.API
dotnet ef database update --project src/NexusFlow.Infrastructure --startup-project src/NexusFlow.API
```

### 3. Run the API

```bash
dotnet run --project src/NexusFlow.API
```

API will be available at:
- HTTP: `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger`
- SignalR Hub: `ws://localhost:5000/hubs/chat`

## 📡 API Endpoints

### Authentication
```http
POST /api/auth/register
POST /api/auth/login
POST /api/auth/refresh
```

### Messages
```http
GET  /api/messages?roomId={id}&before={datetime}&pageSize=50
POST /api/messages (with multipart/form-data for files)
```

### Rooms
```http
GET  /api/rooms
POST /api/rooms
```

## 🔌 SignalR Events

### Client → Server
- `SendMessage(command)` - Send a message
- `JoinRoom(roomId)` - Join a room
- `SendTypingIndicator(roomId)` - Notify typing
- `StopTypingIndicator(roomId)` - Stop typing
- `MarkAsRead(messageId)` - Mark message as read

### Server → Client
- `ReceiveMessage(message)` - New message received
- `UserStatusChanged(userId, isOnline)` - User online/offline
- `UserTyping(roomId, userId)` - User is typing
- `UserStoppedTyping(roomId, userId)` - User stopped typing
- `MessageRead(messageId, userId)` - Message read receipt

## 🏗️ Project Structure

```
src/
├── NexusFlow.Domain/          # Entities, Enums, Interfaces
│   ├── Entities/
│   │   ├── User.cs
│   │   ├── Room.cs
│   │   ├── Message.cs
│   │   ├── ReadReceipt.cs
│   │   └── UserConnection.cs
│   ├── Enums/
│   └── Interfaces/
│
├── NexusFlow.Application/     # CQRS, DTOs, Mappings
│   ├── Features/
│   │   ├── Auth/Commands
│   │   ├── Messages/
│   │   └── Rooms/
│   ├── Common/
│   │   ├── DTOs/
│   │   ├── Interfaces/
│   │   └── Mappings/
│   └── DependencyInjection.cs
│
├── NexusFlow.Infrastructure/  # SignalR, DB, Services
│   ├── Hubs/ChatHub.cs
│   ├── Persistence/ApplicationDbContext.cs
│   ├── Services/
│   │   ├── JwtService.cs
│   │   └── MinioFileStorageService.cs
│   └── DependencyInjection.cs
│
└── NexusFlow.API/             # Controllers, Program.cs
    ├── Controllers/
    ├── Program.cs
    └── appsettings.json
```

## 🧪 Testing the Application

### 1. Register Two Users

```bash
# User 1
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"alice","email":"alice@example.com","password":"Test123!"}'

# User 2
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"bob","email":"bob@example.com","password":"Test123!"}'
```

### 2. Create a Room

```bash
curl -X POST http://localhost:5000/api/rooms \
  -H "Authorization: Bearer <alice_token>" \
  -H "Content-Type: application/json" \
  -d '{"name":"General","type":3,"memberIds":["<bob_user_id>"]}'
```

### 3. Connect to SignalR

Use a SignalR client library or tool like:
- **JavaScript**: `@microsoft/signalr`
- **Postman**: WebSocket support
- **.NET Client**: `Microsoft.AspNetCore.SignalR.Client`

## 🔧 Configuration

Edit `src/NexusFlow.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=nexusflow;Username=nexus;Password=nexus123",
    "Redis": "localhost:6379"
  },
  "Jwt": {
    "Secret": "your-super-secret-key-minimum-32-characters",
    "Issuer": "NexusFlow",
    "Audience": "NexusFlowUsers",
    "ExpirationMinutes": "60"
  },
  "MinIO": {
    "Endpoint": "localhost:9000",
    "AccessKey": "minioadmin",
    "SecretKey": "minioadmin",
    "BucketName": "nexusflow"
  }
}
```

## 📊 Database Schema

Key relationships:
- `Users` → `RoomMembers` ← `Rooms` (Many-to-Many)
- `Users` → `Messages` → `ReadReceipts`
- `Messages` → `Messages` (ReplyTo, self-referencing)
- `Users` → `UserConnections` (SignalR tracking)

## 🚀 Deployment

### Production Checklist
- [ ] Change JWT secret to strong random value
- [ ] Update CORS origins to production URLs
- [ ] Enable HTTPS (`RequireHttpsMetadata = true`)
- [ ] Use managed PostgreSQL (Azure, AWS RDS, etc.)
- [ ] Use managed Redis (Azure Cache, AWS ElastiCache)
- [ ] Replace MinIO with Azure Blob or AWS S3
- [ ] Add proper logging (Serilog)
- [ ] Implement rate limiting
- [ ] Add API versioning

## 📚 Technologies Used

| Layer | Technologies |
|-------|-------------|
| **Backend** | .NET 8, ASP.NET Core |
| **Real-time** | SignalR, Redis |
| **Database** | PostgreSQL 16, EF Core 8 |
| **Authentication** | JWT, BCrypt |
| **CQRS** | MediatR |
| **Mapping** | AutoMapper |
| **File Storage** | MinIO (S3-compatible) |
| **Containerization** | Docker, Docker Compose |

## 🎓 Why This Project Stands Out

1. **Clean Architecture** - Separation of concerns, testable code
2. **CQRS Pattern** - Separates read/write operations
3. **SignalR + Redis** - Real horizontal scaling capability
4. **Security Best Practices** - JWT refresh tokens, BCrypt hashing
5. **Professional Features** - Typing indicators, read receipts, file sharing
6. **Enterprise-Ready** - Pagination, proper error handling, DTOs

## 📝 License

MIT License - feel free to use this for your portfolio!

## 🤝 Contributing

This is a portfolio/learning project, but PRs are welcome!

---

**Built with ❤️ using .NET 8 and Clean Architecture principles**
