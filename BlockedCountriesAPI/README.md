# Blocked Countries API

## 📋 Overview
A .NET 8 Web API for managing blocked countries and validating IP addresses using **IPGeolocation.io** API. The application uses **in-memory storage** with thread-safe operations and includes a background service for automatic cleanup of expired temporal blocks.

---

## 🚀 Features
- ✅ **Block/Unblock Countries**: Permanent or temporary blocking
- ✅ **IP Geolocation Lookup**: Identify country from IP address
- ✅ **Access Control**: Check if IP is blocked
- ✅ **Audit Logging**: Track all blocked access attempts
- ✅ **Pagination & Search**: Efficient data retrieval with filtering
- ✅ **Background Service**: Automatic cleanup every 5 minutes
- ✅ **Thread-Safe Storage**: ConcurrentDictionary & ConcurrentBag
- ✅ **Comprehensive API Documentation**: Interactive Swagger UI

---

## 🛠️ Technologies Used
- **.NET 8** Web API
- **C#** with async/await patterns
- **In-Memory Storage** (No database)
- **IPGeolocation.io** API for geolocation
- **Swagger/OpenAPI** for documentation
- **Newtonsoft.Json** for JSON parsing

---

## 📦 Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- IPGeolocation.io API Key ([Get Free Key](https://ipgeolocation.io/signup.html))
- Any REST client ( Use Swagger UI)

---

## ⚙️ Setup Instructions

### 1. Clone the Repository
```bash
git clone <your-repository-url>
cd BlockedCountriesAPI
```

### 2. Configure API Key

**Option A: User Secrets (Recommended)**
```bash
dotnet user-secrets init
dotnet user-secrets set "GeolocationApiSettings:ApiKey" "YOUR_API_KEY_HERE"
```

**Option B: appsettings.Development.json**
Create a file `appsettings.Development.json`:
```json
{
  "GeolocationApiSettings": {
    "Provider": "IPGeolocation",
    "BaseUrl": "https://api.ipgeolocation.io",
    "ApiKey": "YOUR_API_KEY_HERE"
  }
}
```
⚠️ **Note**: This file is in `.gitignore` for security.

### 3. Restore Dependencies
```bash
dotnet restore
```

### 4. Run the Application
```bash
dotnet run
```

### 5. Access Swagger UI
Navigate to: `https://localhost:7258/swagger`

---

## 📡 API Endpoints

### 🔒 Country Blocking

#### 1. Block Country (Permanent)
**POST** `/api/countries/block`

**Request Body:**
```json
{
  "countryCode": "US",
  "countryName": "United States"
}
```

**Response:** `200 OK`
```json
{
  "message": "Country blocked successfully"
}
```

---

#### 2. Unblock Country
**DELETE** `/api/countries/block/{countryCode}`

**Example:** `DELETE /api/countries/block/US`

**Response:** `200 OK`
```json
{
  "message": "Country unblocked successfully"
}
```

**Error:** `404 Not Found` if country is not blocked

---

#### 3. Get Blocked Countries (with Pagination & Search)
**GET** `/api/countries/blocked?page=1&pageSize=10&search=US`

**Query Parameters:**
- `page` (default: 1)
- `pageSize` (default: 10, max: 100)
- `search` (optional: filter by country code or name)

**Response:**
```json
{
  "items": [
    {
      "countryCode": "US",
      "countryName": "United States",
      "type": "Permanent",
      "expiresAtUtc": null
    }
  ],
  "page": 1,
  "pageSize": 10,
  "total": 1
}
```

---

#### 4. Temporary Block Country
**POST** `/api/countries/temporal-block`

**Request Body:**
```json
{
  "countryCode": "EG",
  "durationMinutes": 120
}
```

**Validation:**
- `durationMinutes`: 1-1440 (1 minute to 24 hours)
- `countryCode`: 2-letter ISO code

**Response:** `200 OK`
```json
{
  "message": "Country temporarily blocked",
  "countryCode": "EG",
  "expiresAt": "2025-10-25T10:30:00Z"
}
```

**Error:** `409 Conflict` if already blocked

---

### 🌍 IP Validation

#### 5. IP Lookup
**GET** `/api/ip/lookup?ipAddress=8.8.8.8`

**Query Parameters:**
- `ipAddress` (optional: if omitted, uses caller's IP)

**Response:**
```json
{
  "ip": "8.8.8.8",
  "countryCode": "US",
  "countryName": "United States",
  "isp": "Google LLC"
}
```

**Error:** `400 Bad Request` for invalid IP format

---

#### 6. Check if IP is Blocked
**GET** `/api/ip/check-block`

Automatically detects caller's IP address.

**Response:**
```json
{
  "ip": "8.8.8.8",
  "country": "United States",
  "countryCode": "US",
  "isBlocked": true,
  "message": "Access blocked"
}
```

---

### 📊 Logging

#### 7. Get Blocked Attempts Log
**GET** `/api/logs/blocked-attempts?page=1&pageSize=10`

**Response:**
```json
{
  "items": [
    {
      "ip": "8.8.8.8",
      "timestampUtc": "2025-10-25T08:30:00Z",
      "countryCode": "US",
      "isBlocked": true,
      "userAgent": "Mozilla/5.0..."
    }
  ],
  "page": 1,
  "pageSize": 10,
  "total": 15
}
```

---

## 🏗️ Project Structure
```
BlockedCountriesAPI/
├── BackgroundServices/
│   └── TemporalBlockCleanupService.cs    # Runs every 5 minutes
├── Common/
│   ├── Constants.cs                      # App constants
│   └── Enums.cs                          # BlockType enum
├── Configuration/
│   └── GeolocationApiSettings.cs         # API settings
├── Controllers/
│   ├── CountriesController.cs            # Blocking endpoints
│   ├── IpController.cs                   # IP validation endpoints
│   └── LogsController.cs                 # Logging endpoints
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs    # Global error handler
├── Models/
│   ├── Entities/                         # Domain models
│   ├── Requests/                         # Request DTOs
│   └── Responses/                        # Response DTOs
├── Repositories/
│   ├── Interfaces/
│   └── Implementations/                  # In-memory storage
├── Services/
│   ├── Interfaces/
│   └── Implementations/                  # Business logic
├── Validators/
│   └── IpAddressValidator.cs             # IP validation
├── Program.cs                            # App entry point
└── appsettings.json                      # Configuration
```

---

## 🧪 Testing

### Using Swagger UI
1. Navigate to `https://localhost:7258/swagger`
2. Test each endpoint using "Try it out" button
3. View request/response details

### Using cURL

**Block a country:**
```bash
curl -X POST "https://localhost:7258/api/countries/block" \
  -H "Content-Type: application/json" \
  -d '{"countryCode":"US","countryName":"United States"}'
```

**Check your IP:**
```bash
curl "https://localhost:7258/api/ip/check-block"
```

---

## 🔐 Security Notes

- ⚠️ **Never commit API keys to Git**
- Use User Secrets or Environment Variables
- `appsettings.Development.json` is in `.gitignore`
- All times stored and returned in UTC

---

## 🎯 Key Design Decisions

### In-Memory Storage
- **Thread-safe**: `ConcurrentDictionary` & `ConcurrentBag`
- **Fast**: No database overhead
- **Simple**: No migrations or connection strings

### Background Service
- Runs every 5 minutes
- Removes expired temporal blocks automatically
- Lightweight and efficient

### Pagination & Sorting
- Temporal blocks appear first (have expiration)
- Then alphabetically by country code
- Consistent ordering across requests

### Error Handling
- Global exception middleware
- Proper HTTP status codes
- Detailed error messages

---

## 📝 API Rate Limits
- **IPGeolocation.io Free Tier**: 1,500 requests/day
- Consider caching results for production

---

## 🐛 Known Limitations
- Data is lost on application restart (in-memory storage)
- Localhost IPs (127.0.0.1, ::1) converted to 8.8.8.8 for testing
- No authentication/authorization implemented

---

## 📧 Contact
**Developer**: Abo El Hassan  
**Email**: [mamdohbassem2@gmail.com]

---

## 📄 License
This project was created as part of a technical assessment.

---

## 🙏 Acknowledgments
- IPGeolocation.io for geolocation API
- .NET Team for excellent framework
- Swagger/OpenAPI for API documentation tools