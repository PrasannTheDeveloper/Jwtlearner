<div align="center">

# 🔐 JWT Authentication in ASP.NET Core (.NET 9)

A simple authentication API built with **ASP.NET Core Web API (.NET 9)** demonstrating **JWT Authentication**, **Refresh Tokens**, **Password Hashing**, and **Role-Based Authorization**.

<img src="https://img.shields.io/badge/.NET-9-512BD4?style=for-the-badge&logo=.net" />
<img src="https://img.shields.io/badge/ASP.NET%20Core-Web%20API-5C2D91?style=for-the-badge" />
<img src="https://img.shields.io/badge/Entity%20Framework-Core-6DB33F?style=for-the-badge" />
<img src="https://img.shields.io/badge/JWT-Authentication-orange?style=for-the-badge" />
<img src="https://img.shields.io/badge/SQL%20Server-Database-red?style=for-the-badge&logo=microsoftsqlserver" />

</div>

---

# 📖 About

This project was built to learn how authentication works in ASP.NET Core before integrating ASP.NET Core Identity into larger projects.

It demonstrates the complete authentication flow using **JWT Access Tokens** and **Refresh Tokens**, while securely storing passwords using **Microsoft PasswordHasher**.

---

# ✨ Features

- ✅ User Registration
- ✅ User Login
- ✅ JWT Access Token Generation
- ✅ Refresh Token Generation
- ✅ Secure Password Hashing
- ✅ Token Refresh Endpoint
- ✅ Role-Based Authorization
- ✅ Protected API Endpoints
- ✅ Entity Framework Core
- ✅ SQL Server Database

---

# 📁 Project Structure

```text
JwtLearner
│
├── Controllers
│   └── AuthController.cs
│
├── Data
│   └── ApplicationDbContext.cs
│
├── Entities
│   └── User.cs
│
├── Models
│   ├── UserDto.cs
│   ├── TokenResponseDto.cs
│   └── RefreshTokenRequestDto.cs
│
├── Services
│   ├── IAuthService.cs
│   └── AuthService.cs
│
├── Migrations
│
└── Program.cs
```

---

# 🧠 Authentication Flow

```text
Register
   │
   ▼
Password is Hashed
   │
   ▼
Saved to SQL Server
   │
   ▼
Login
   │
   ▼
Verify Password
   │
   ▼
Generate JWT Access Token
Generate Refresh Token
   │
   ▼
Return Tokens
   │
   ▼
Client Calls Protected APIs
   │
   ▼
Access Token Expires
   │
   ▼
Refresh Token Generates New Access Token
```

---

# 🔑 JWT Claims

The generated JWT contains:

- User Id
- Username
- User Role

These claims are later used for authentication and authorization.

---

# 🔒 Password Security

Passwords are **never stored as plain text**.

This project uses:

```csharp
PasswordHasher<User>
```

to securely hash passwords before storing them in the database.

---

# 🔄 Refresh Tokens

Each user stores:

```csharp
RefreshToken
RefreshTokenExpiryTime
```

When the Access Token expires, the Refresh Token can be exchanged for a new Access Token without requiring the user to log in again.

---

# 👮 Authorization

The project demonstrates:

### Authenticated Endpoint

```http
GET /api/auth
```

Requires:

```text
Authorization: Bearer <AccessToken>
```

---

### Admin Only Endpoint

```http
GET /api/auth/admin-only
```

Protected using:

```csharp
[Authorize(Roles = "Admin")]
```

Only users with the **Admin** role can access this endpoint.

---

# 📦 API Endpoints

| Method | Endpoint | Description |
|---------|----------|-------------|
| POST | `/api/auth/register` | Register User |
| POST | `/api/auth/login` | Login User |
| POST | `/api/auth/refresh-token` | Generate New Access Token |
| GET | `/api/auth` | Protected Endpoint |
| GET | `/api/auth/admin-only` | Admin Only Endpoint |

---

# ⚙️ Technologies Used

- ASP.NET Core Web API (.NET 9)
- Entity Framework Core
- SQL Server
- JWT Authentication
- Microsoft Identity PasswordHasher
- Dependency Injection
- Authorization Attributes

---

# 🚀 Future Improvements

- ASP.NET Core Identity
- Email Verification
- Password Reset
- Refresh Token Rotation
- Multiple Refresh Tokens per User
- Logout Endpoint
- User Management
- Clean Architecture
- Unit Testing

---

# 📚 What I Learned

Through this project I learned:

- Creating JWT Access Tokens
- Refresh Token Authentication
- Password Hashing
- Claims-Based Authentication
- Role-Based Authorization
- Entity Framework Core
- Dependency Injection
- Secure Authentication Practices
- Building Authentication APIs from scratch

---

# ▶️ Getting Started

Clone the repository

```bash
git clone https://github.com/yourusername/JwtLearner.git
```

Navigate into the project

```bash
cd JwtLearner
```

Restore packages

```bash
dotnet restore
```

Update your connection string and JWT settings inside:

```text
appsettings.json
```

Apply migrations

```bash
dotnet ef database update
```

Run the project

```bash
dotnet run
```

---

# ⚠️ Note

This project was created for learning purposes to understand how JWT authentication works internally before using **ASP.NET Core Identity** in production applications.

---

<div align="center">

### ⭐ If you found this project useful, consider giving it a Star!

</div>
