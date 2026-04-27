# URL Shortener API

A simple and clean URL Shortener Web API built with **ASP.NET Core** and demonstrates good coding practices, clean architecture, and real-world API design.

## Features

- ✅ **Shorten Long URLs** - Convert long URLs into short, memorable codes
- ✅ **Custom Short Codes** - Optionally specify your own short code
- ✅ **URL Expiration** - Set expiration times for links (optional)
- ✅ **Click Tracking** - Track how many times each shortened URL is accessed
- ✅ **Statistics** - Get detailed statistics for any shortened URL
- ✅ **URL Validation** - Validates URLs before shortening
- ✅ **In-Memory Storage** - Fast, no database dependencies
- ✅ **Thread-Safe** - Proper locking mechanisms for concurrent access
- ✅ **Clean Architecture** - Well-organized code with separation of concerns
- ✅ **Comprehensive Documentation** - XML comments and OpenAPI/Swagger support

## Project Structure

```
URLShortener/
├── Controllers/
│   └── UrlsController.cs          # API endpoints
├── Services/
│   ├── IUrlShorteningService.cs   # Service interface
│   └── UrlShorteningService.cs    # Service implementation
├── Models/
│   ├── ShortenUrlRequest.cs       # Request DTO
│   ├── ShortenUrlResponse.cs      # Response DTO
│   ├── UrlEntry.cs               # Internal model
│   └── UrlStatistics.cs           # Statistics model
├── Exceptions/
│   ├── UrlNotFoundException.cs
│   ├── UrlExpiredException.cs
│   ├── InvalidUrlException.cs
│   └── DuplicateShortCodeException.cs
├── Program.cs                      # Application configuration
└── README.md                       # This file
```

## Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022 / Visual Studio Code
- Postman or any REST client (optional, for testing)

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/yourusername/URLShortener.git
cd URLShortener
```

### 2. Build the Project

```bash
dotnet build
```

### 3. Run the Application

```bash
dotnet run
```

The API will be available at:
- **HTTP**: `http://localhost:5000`
- **HTTPS**: `https://localhost:5001`
- **Swagger UI**: `http://localhost:5000/swagger`

## API Endpoints

### 1. Shorten a URL

**Endpoint:** `POST /api/urls/shorten`

**Request:**
```json
{
  "longUrl": "https://www.example.com/very/long/url/path",
  "customCode": "mycode",
  "expirationMinutes": 1440
}
```

**Response (200 OK):**
```json
{
  "shortCode": "mycode",
  "shortenedUrl": "http://localhost:5000/mycode",
  "originalUrl": "https://www.example.com/very/long/url/path",
  "createdAt": "2026-04-27T10:30:45.123Z",
  "expiresAt": "2026-04-28T10:30:45.123Z"
}
```

**Error Response (400 Bad Request):**
```json
{
  "error": "The provided URL 'invalid-url' is invalid."
}
```

---

### 2. Redirect to Original URL

**Endpoint:** `GET /{shortCode}`

**Example:** `GET /mycode`

**Response:**
- **301 Moved Permanently** - Redirects to the original URL
- **404 Not Found** - If the short code doesn't exist or has expired

---

### 3. Get URL Statistics

**Endpoint:** `GET /api/urls/stats/{shortCode}`

**Response (200 OK):**
```json
{
  "shortCode": "mycode",
  "originalUrl": "https://www.example.com/very/long/url/path",
  "clickCount": 5,
  "createdAt": "2026-04-27T10:30:45.123Z",
  "lastAccessedAt": "2026-04-27T11:45:20.456Z",
  "expiresAt": "2026-04-28T10:30:45.123Z",
  "isExpired": false
}
```

---

### 4. Check If Short Code Exists

**Endpoint:** `GET /api/urls/exists/{shortCode}`

**Response (200 OK):**
```json
{
  "shortCode": "mycode",
  "exists": true
}
```

---

### 5. Health Check

**Endpoint:** `GET /health`

**Response (200 OK):**
```json
{
  "status": "healthy"
}
```

## Sample Requests

### Using Postman

#### 1. Shorten a URL
```
POST http://localhost:5000/api/urls/shorten
Content-Type: application/json

{
  "longUrl": "https://github.com/your-username/your-repo"
}
```

#### 2. Shorten with Custom Code
```
POST http://localhost:5000/api/urls/shorten
Content-Type: application/json

{
  "longUrl": "https://www.example.com/documentation",
  "customCode": "docs"
}
```

#### 3. Shorten with Expiration (24 hours)
```
POST http://localhost:5000/api/urls/shorten
Content-Type: application/json

{
  "longUrl": "https://www.example.com/temporary-link",
  "expirationMinutes": 1440
}
```

#### 4. Get Statistics
```
GET http://localhost:5000/api/urls/stats/docs
```

#### 5. Access Shortened URL
```
GET http://localhost:5000/docs
```

### Using cURL

```bash
# Shorten a URL
curl -X POST http://localhost:5000/api/urls/shorten \
  -H "Content-Type: application/json" \
  -d '{"longUrl":"https://www.example.com/very/long/path"}'

# Get statistics
curl http://localhost:5000/api/urls/stats/abc123

# Check if short code exists
curl http://localhost:5000/api/urls/exists/abc123
```

## Design Patterns & Architecture

### 1. **Dependency Injection**
- Service interface `IUrlShorteningService` is injected into the controller
- Single responsibility principle - each class has one job

### 2. **Data Transfer Objects (DTOs)**
- Separate request and response models
- Input validation through DTOs

### 3. **Exception Handling**
- Custom exceptions for different error scenarios
- Proper HTTP status codes (400, 404, etc.)

### 4. **Thread Safety**
- Lock mechanism for concurrent access to in-memory storage
- Safe multi-threaded operations

### 5. **Validation**
- URL format validation
- Custom code format validation
- Duplicate code detection

### 6. **Logging & Documentation**
- XML comments for all public members
- Swagger/OpenAPI integration for interactive documentation

## Key Implementation Details

### Short Code Generation
- Default length: 6 characters
- Characters: `a-z, A-Z, 0-9`
- Automatic collision detection

### URL Validation
- Must be absolute URI (http/https)
- Format validation using `Uri.TryCreate()`

### Expiration Handling
- Optional expiration time in minutes
- Checked on every redirect
- Returns 404 if expired

### Click Tracking
- Incremented on each redirect
- Last access timestamp recorded
- Thread-safe operations

## Future Enhancements

- [ ] Database integration (SQL Server, PostgreSQL)
- [ ] User authentication and authorization
- [ ] Rate limiting
- [ ] Analytics dashboard
- [ ] Bulk URL shortening
- [ ] URL preview before redirect
- [ ] QR code generation
- [ ] Administrative endpoints (delete, update)
- [ ] Integration tests
- [ ] Docker support

## Testing

### Run Tests

```bash
dotnet test
```

### Manual Testing with Swagger

1. Navigate to `http://localhost:5000/swagger`
2. Try out the endpoints directly in the UI

## Common Issues

### Issue: Port Already in Use
**Solution:** Change the port in `appsettings.json` or `Properties/launchSettings.json`

### Issue: HTTPS Certificate Error
**Solution:** In development, you can disable HTTPS redirect in `Program.cs` or trust the development certificate

### Issue: Custom Code Already Exists
**Solution:** Use a different custom code or let the API generate one automatically

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Contact

For questions or feedback, please open an issue on GitHub.

---

**Built with ❤️ using ASP.NET Core**
