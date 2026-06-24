## Hotel Availability API

.NET 10 REST API for hotel room availability search.

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (recomended)

### Quick start (Docker)

```bash
docker compose up --build -d
```

Swagger UI: http://localhost:8080/swagger

### Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/v1/hotels/{hotelId}/availability/search` | Search available rooms |
| POST | `/api/v1/hotels/{hotelId}/rooms/{roomId}/booking` | Create booking (501 stub) |
| GET | `/health` | Health check |

### Example search request

```http
POST /api/v1/hotels/1/availability/search
Content-Type: application/json

{
  "checkIn": "2026-07-01",
  "checkOut": "2026-07-05",
  "adults": 2,
  "childrenAges": [5, 10]
}
```

Room 101 at hotel 1 is booked for 2026-07-01 → 2026-07-05 (seed data).
