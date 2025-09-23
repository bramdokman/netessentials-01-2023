# Security Policy

## Supported Versions

This project is an educational training material. Security updates will be provided for:

| Version | Supported          |
| ------- | ------------------ |
| Latest  | :white_check_mark: |
| Older   | :x:                |

## Reporting a Vulnerability

If you discover a security vulnerability in this educational project, please report it by:

1. **DO NOT** create a public issue
2. Send details to the project maintainer via private message or email
3. Include:
   - Description of the vulnerability
   - Steps to reproduce
   - Potential impact
   - Suggested fix (if available)

## Security Best Practices

This codebase contains educational examples that demonstrate various .NET concepts. When using this code as reference:

### 1. Authentication & Authorization
- Never hardcode credentials in source code
- Use environment variables or secure configuration management
- Implement proper authentication mechanisms for production use
- Use Azure Key Vault or similar services for secrets

### 2. Cryptography
- Use modern cryptographic algorithms (RSA.Create() instead of RSACryptoServiceProvider)
- Use OAEP padding (RSAEncryptionPadding.OaepSHA256) instead of PKCS1
- Ensure proper key management and rotation
- Use at least 2048-bit RSA keys

### 3. Serialization
- Avoid TypeNameHandling.All in JSON.NET to prevent remote code execution
- Implement custom SerializationBinder to control allowed types
- Validate all deserialized data

### 4. Input Validation
- Validate and sanitize all user inputs
- Prevent path traversal attacks by validating file paths
- Use Path.Combine() and verify paths stay within allowed directories
- Implement proper input validation on all forms and APIs

### 5. Dependency Management
- Keep all NuGet packages updated to latest stable versions
- Regularly scan for known vulnerabilities
- Review dependency licenses and security advisories

### 6. Logging & Monitoring
- Never log sensitive information (passwords, tokens, keys)
- Sanitize authentication headers before logging
- Implement proper error handling without exposing system details

### 7. HTTPS & Transport Security
- Always use HTTPS in production
- Disable HTTP endpoints for production deployments
- Implement proper SSL/TLS configuration

## Security Tools

We recommend using the following tools to scan for vulnerabilities:

- **dotnet list package --vulnerable** - Check for vulnerable NuGet packages
- **OWASP Dependency Check** - Scan dependencies for known vulnerabilities
- **SonarQube** - Static code analysis for security issues
- **Security Code Scan** - .NET security static analysis

## Security Configuration Files

Example configuration files are provided with `.example` extensions:
- `appsettings.json.example` - Configuration template
- `.env.example` - Environment variable template

Copy these files and add your actual values. Never commit files containing real credentials.

## Compliance

This educational project demonstrates security best practices aligned with:
- OWASP Top 10
- CWE/SANS Top 25
- Microsoft Security Development Lifecycle (SDL)

## Contact

For security concerns specific to this educational material, please contact the course instructor or training coordinator.

## Acknowledgments

We appreciate responsible disclosure of security vulnerabilities to help keep our educational materials secure and up-to-date.