# Unit Conversion API

A RESTful ASP.NET Core Web API for converting values between different units of measurement. The API supports conversions across multiple categories including length, temperature, and weight/mass. It is designed with scalability and maintainability in mind using the Strategy Pattern, allowing easy addition of new conversion types in the future.

## Features

- Convert values between different units of measurement
- Supports multiple conversion categories:
  - Length
  - Temperature
  - Weight/Mass
- RESTful API design
- Interactive API documentation using Swagger/OpenAPI
- Global exception handling with consistent error responses
- Input validation using Data Annotations
- Unit tests using xUnit and FluentAssertions
- Extensible architecture using Strategy Pattern and Dependency Injection

---

## Supported Conversion Categories

### Length

| Unit |
|-------|
| Meter |
| Kilometer |
| Foot |
| Inch |
| Mile |

### Temperature

| Unit |
|-------|
| Celsius |
| Fahrenheit |
| Kelvin |

### Weight / Mass

| Unit |
|-------|
| Kilogram |
| Gram |
| Pound |
| Ounce |

---

## Technology Stack

- **Framework:** ASP.NET Core (.NET 9)
- **Language:** C#
- **API Documentation:** Swagger / OpenAPI
- **Testing Framework:** xUnit
- **Assertion Library:** FluentAssertions
- **Dependency Injection:** Built-in ASP.NET Core DI Container

> Replace `.NET 9` with `.NET 8` if your project uses .NET 8.

---

## Project Structure

```text
UnitConversionApi/
│
├── src/
│   └── UnitConversionApi/
│       ├── Controllers/
│       │   └── ConversionsController.cs
│       │
│       ├── Models/
│       │   ├── ConversionRequest.cs
│       │   ├── ConversionResponse.cs
│       │   └── ErrorResponse.cs
│       │
│       ├── Services/
│       │   ├── ConversionService.cs
│       │   ├── Interfaces/
│       │   │   ├── IConversionService.cs
│       │   │   └── IUnitConverter.cs
│       │   │
│       │   └── Converters/
│       │       ├── LengthConverter.cs
│       │       ├── TemperatureConverter.cs
│       │       └── WeightConverter.cs
│       │
│       ├── Middleware/
│       │   └── ExceptionMiddleware.cs
│       │
│       ├── Program.cs
│       └── appsettings.json
│
├── tests/
│   └── UnitConversionApi.Tests/
│       └── Converters/
│           ├── LengthConverterTests.cs
│           ├── TemperatureConverterTests.cs
│           └── WeightConverterTests.cs
│
├── UnitConversionApi.sln
└── README.md
```

---

## API Endpoint

### Convert Units

**Endpoint**

```http
POST /api/conversions
```

### Request Body

```json
{
  "category": "Length",
  "fromUnit": "Meter",
  "toUnit": "Foot",
  "value": 10
}
```

### Successful Response

**Status Code:** `200 OK`

```json
{
  "originalValue": 10,
  "fromUnit": "Meter",
  "toUnit": "Foot",
  "convertedValue": 32.8084
}
```

---

## Example Requests

### Length Conversion

**Request**

```json
{
  "category": "Length",
  "fromUnit": "Meter",
  "toUnit": "Foot",
  "value": 5
}
```

**Response**

```json
{
  "originalValue": 5,
  "fromUnit": "Meter",
  "toUnit": "Foot",
  "convertedValue": 16.4042
}
```

---

### Temperature Conversion

**Request**

```json
{
  "category": "Temperature",
  "fromUnit": "Celsius",
  "toUnit": "Fahrenheit",
  "value": 100
}
```

**Response**

```json
{
  "originalValue": 100,
  "fromUnit": "Celsius",
  "toUnit": "Fahrenheit",
  "convertedValue": 212
}
```

---

### Weight Conversion

**Request**

```json
{
  "category": "Weight",
  "fromUnit": "Kilogram",
  "toUnit": "Pound",
  "value": 10
}
```

**Response**

```json
{
  "originalValue": 10,
  "fromUnit": "Kilogram",
  "toUnit": "Pound",
  "convertedValue": 22.0463
}
```

---

## Error Handling

The API returns meaningful error messages for invalid requests.

### Unsupported Conversion Category

**Request**

```json
{
  "category": "Volume",
  "fromUnit": "Liter",
  "toUnit": "Gallon",
  "value": 10
}
```

**Response**

**Status Code:** `400 Bad Request`

```json
{
  "message": "Unsupported category: Volume"
}
```

---

### Unsupported Unit

**Request**

```json
{
  "category": "Length",
  "fromUnit": "LightYear",
  "toUnit": "Meter",
  "value": 1
}
```

**Response**

**Status Code:** `400 Bad Request`

```json
{
  "message": "Unsupported unit: LightYear"
}
```

---

### Invalid Request Payload

**Request**

```json
{
  "category": "Length",
  "value": 10
}
```

**Response**

**Status Code:** `400 Bad Request`

```json
{
  "errors": {
    "FromUnit": [
      "The FromUnit field is required."
    ],
    "ToUnit": [
      "The ToUnit field is required."
    ]
  }
}
```

---

## Getting Started

### Prerequisites

Ensure you have the following installed:

- .NET SDK 8.0 or later
- Git

Verify .NET installation:

```bash
dotnet --version
```

---

## Running the Application Locally

### 1. Clone the Repository

```bash
git clone https://github.com/<your-username>/unit-conversion-api.git
cd unit-conversion-api
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Build the Solution

```bash
dotnet build
```

### 4. Run the Application

```bash
dotnet run --project src/UnitConversionApi
```

The application will start and display URLs similar to:

```text
Now listening on: http://localhost:5009
Now listening on: https://localhost:7091
```

---

## Swagger Documentation

Once the application is running, access Swagger UI at:

```text
https://localhost:<port>/swagger
```

or

```text
http://localhost:<port>/swagger
```

Swagger provides an interactive interface for testing all API endpoints.

---

## Running Unit Tests

Execute all tests using:

```bash
dotnet test
```

Expected output:

```text
Passed! All tests passed.

Total tests: 10
Passed: 10
Failed: 0
Skipped: 0
```

---

## Design Decisions and Trade-offs

### Strategy Pattern

The conversion logic is implemented using the Strategy Pattern through the `IUnitConverter` interface and dedicated converter classes.

#### Benefits

- Supports future expansion without modifying existing code
- Follows the Open/Closed Principle
- Improves maintainability and readability

Adding support for a new conversion category only requires implementing a new converter class and registering it with dependency injection.

Example:

```csharp
public class VolumeConverter : IUnitConverter
{
    public string Category => "Volume";

    public double Convert(double value, string fromUnit, string toUnit)
    {
        // Conversion logic
    }
}
```

---

### Dependency Injection

ASP.NET Core's built-in Dependency Injection container is used to manage services and converter registrations.

#### Benefits

- Loose coupling between components
- Improved testability
- Better separation of concerns

---

### Global Exception Handling

A custom middleware is used to centralize exception handling and return consistent error responses.

#### Benefits

- Avoids repetitive try-catch blocks
- Standardized API responses
- Easier maintenance

---

### Hardcoded Conversion Factors

Conversion factors are currently hardcoded to satisfy assignment requirements.

#### Trade-off

While hardcoded values simplify implementation, a production-ready solution could store conversion data in:

- Database
- Configuration files
- External services

This would allow supporting hundreds of units and conversion types dynamically.

---

### Unit Testing

Unit tests are written for all converter implementations to validate:

- Conversion accuracy
- Edge cases
- Invalid inputs

This helps prevent regressions during future enhancements.

---

## Future Enhancements

Potential improvements include:

- Support for additional conversion categories (Volume, Area, Time, Speed)
- Integration tests for API endpoints
- Docker support
- CI/CD pipeline integration
- Persisting conversion definitions in a database
- Caching frequently used conversions
- API versioning
- Authentication and authorization

---

## Assumptions

- Conversion factors are assumed to be accurate based on standard unit definitions.
- Units are case-insensitive.
- The API currently supports only the units specified in this documentation.
- Conversion data is maintained within the application code.

---

## License

This project was developed as part of a technical assessment and is intended solely for evaluation purposes.