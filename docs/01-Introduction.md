# Introduction to JWT Authentication

## What is JWT?

JWT (JSON Web Token) is a compact, URL-safe token format used for securely transmitting information between parties. It consists of three parts separated by dots (`.`):

```
header.payload.signature
```

### JWT Structure

1. **Header**: Contains token type and signing algorithm
   ```json
   {
     "alg": "HS256",
     "typ": "JWT"
   }
   ```

2. **Payload**: Contains claims (user data)
   ```json
   {
     "sub": "1234567890",
     "name": "John Doe",
     "email": "john@example.com",
     "role": "Admin",
     "exp": 1516239022
   }
   ```

3. **Signature**: Ensures token integrity
   ```
   HMACSHA256(
     base64UrlEncode(header) + "." + base64UrlEncode(payload),
     secret
   )
   ```

## Why Use JWT?

### Advantages

1. **Stateless**: No server-side session storage needed
2. **Scalable**: Works across multiple servers
3. **Self-contained**: All user info in the token
4. **Standard**: Widely supported across platforms

### Disadvantages

1. **Cannot revoke easily**: Tokens valid until expiration
2. **Size**: Larger than session IDs
3. **Security**: Must protect secret key

## Access Tokens vs Refresh Tokens

### Access Token
- **Short-lived** (15 minutes)
- Used for API authentication
- Contains user claims
- Stateless validation

### Refresh Token
- **Long-lived** (7 days)
- Used to get new access tokens
- Stored in database (can be revoked)
- More secure than long-lived access tokens

## Authentication Flow

```
┌─────────┐         ┌─────────┐         ┌─────────┐
│ Client  │         │  API    │         │Database │
└────┬────┘         └────┬────┘         └────┬────┘
     │                   │                   │
     │ 1. Login          │                   │
     ├──────────────────>│                   │
     │                   │ 2. Verify User    │
     │                   ├──────────────────>│
     │                   │<──────────────────┤
     │                   │                   │
     │ 3. Access +       │                   │
     │    Refresh Token  │                   │
     │<──────────────────┤                   │
     │                   │ 4. Store Refresh  │
     │                   │    Token          │
     │                   ├──────────────────>│
     │                   │                   │
     │ 5. API Request    │                   │
     │    + Access Token │                   │
     │──────────────────>│                   │
     │                   │ 6. Validate Token │
     │                   │                   │
     │ 7. Response       │                   │
     │<──────────────────┤                   │
     │                   │                   │
     │ 8. Token Expired  │                   │
     │    Refresh Request│                   │
     │──────────────────>│                   │
     │                   │ 9. Validate       │
     │                   │    Refresh Token  │
     │                   ├──────────────────>│
     │                   │<──────────────────┤
     │                   │                   │
     │ 10. New Tokens    │                   │
     │<──────────────────┤                   │
     │                   │ 11. Revoke Old    │
     │                   │     Refresh Token │
     │                   ├──────────────────>│
```

## Security Considerations

1. **HTTPS Only**: Always use HTTPS in production
2. **Token Storage**: Store tokens securely (httpOnly cookies preferred)
3. **Token Expiration**: Keep access tokens short-lived
4. **Token Rotation**: Rotate refresh tokens on use
5. **Secret Key**: Use strong, randomly generated secrets
6. **Token Revocation**: Implement logout functionality

## Next Steps

- [Project Setup](02-Project-Setup.md)
- [Domain Layer](03-Domain-Layer.md)
- [Infrastructure Layer](04-Infrastructure-Layer.md)

