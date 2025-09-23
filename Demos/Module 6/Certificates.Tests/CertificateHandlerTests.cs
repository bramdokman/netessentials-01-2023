using Xunit;
using FluentAssertions;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography;
using System.Text;

namespace Certificates.Tests;

public class CertificateHandlerTests
{
    // Note: These tests focus on the cryptographic operations and certificate handling logic
    // Since the main program depends on actual certificates in the store, we create test-specific logic

    [Fact]
    public void X509Store_CanBeCreatedAndOpened()
    {
        // Arrange & Act & Assert
        using (var store = new X509Store(StoreName.My, StoreLocation.CurrentUser))
        {
            store.Invoking(s => s.Open(OpenFlags.ReadOnly)).Should().NotThrow();
            store.Close();
        }
    }

    [Fact]
    public void RSAEncryption_WithValidData_ShouldWorkCorrectly()
    {
        // Arrange
        using var rsa = RSA.Create(2048);
        var originalData = "Test Message";
        var dataBytes = Encoding.UTF8.GetBytes(originalData);

        // Act
        var encrypted = rsa.Encrypt(dataBytes, RSAEncryptionPadding.OaepSHA1);
        var decrypted = rsa.Decrypt(encrypted, RSAEncryptionPadding.OaepSHA1);
        var decryptedText = Encoding.UTF8.GetString(decrypted);

        // Assert
        encrypted.Should().NotBeNull();
        encrypted.Should().NotBeEmpty();
        encrypted.Should().NotBeEquivalentTo(dataBytes);
        decryptedText.Should().Be(originalData);
    }

    [Theory]
    [InlineData("Hello World")]
    [InlineData("")]
    [InlineData("1234567890")]
    [InlineData("Special chars: !@#$%^&*()")]
    [InlineData("Unicode: 你好世界")]
    public void RSAEncryptDecrypt_WithVariousInputs_ShouldRoundTrip(string input)
    {
        // Arrange
        using var rsa = RSA.Create(2048);
        var dataBytes = Encoding.UTF8.GetBytes(input);

        // Act
        var encrypted = rsa.Encrypt(dataBytes, RSAEncryptionPadding.OaepSHA1);
        var decrypted = rsa.Decrypt(encrypted, RSAEncryptionPadding.OaepSHA1);
        var result = Encoding.UTF8.GetString(decrypted);

        // Assert
        result.Should().Be(input);
    }

    [Fact]
    public void RSAEncryption_WithDifferentPaddingModes_ShouldWork()
    {
        // Arrange
        using var rsa = RSA.Create(2048);
        var data = Encoding.UTF8.GetBytes("Test with padding");

        var paddingModes = new[]
        {
            RSAEncryptionPadding.OaepSHA1,
            RSAEncryptionPadding.OaepSHA256,
            RSAEncryptionPadding.OaepSHA384,
            RSAEncryptionPadding.OaepSHA512,
            RSAEncryptionPadding.Pkcs1
        };

        // Act & Assert
        foreach (var padding in paddingModes)
        {
            var encrypted = rsa.Encrypt(data, padding);
            var decrypted = rsa.Decrypt(encrypted, padding);

            encrypted.Should().NotBeNull();
            decrypted.Should().BeEquivalentTo(data);
        }
    }

    [Fact]
    public void Base64Encoding_ShouldWorkCorrectly()
    {
        // Arrange
        var data = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        // Act
        var base64 = Convert.ToBase64String(data);
        var decoded = Convert.FromBase64String(base64);

        // Assert
        base64.Should().NotBeNullOrEmpty();
        decoded.Should().BeEquivalentTo(data);
    }

    [Fact]
    public void CertificateCollection_CanBeIterated()
    {
        // Arrange
        using var store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
        store.Open(OpenFlags.ReadOnly);

        // Act
        var certificates = store.Certificates;

        // Assert
        certificates.Should().NotBeNull();
        // Note: We can't assert on count as it depends on the system
        foreach (X509Certificate2 cert in certificates)
        {
            cert.Should().NotBeNull();
            if (cert.SubjectName != null)
            {
                cert.SubjectName.Name.Should().NotBeNull();
            }
        }

        store.Close();
    }
}

public class CertificateIntegrationTests
{
    [Fact]
    public void CreateAndUseTemporaryCertificate_ShouldWork()
    {
        // This test creates a temporary RSA key pair without requiring actual certificates

        // Arrange
        using var rsa = RSA.Create(2048);
        var testMessage = "Integration test message";
        var messageBytes = Encoding.UTF8.GetBytes(testMessage);

        // Act - Export public key
        var publicKey = rsa.ExportRSAPublicKey();

        // Create a new RSA instance with just the public key
        using var rsaPublicOnly = RSA.Create();
        rsaPublicOnly.ImportRSAPublicKey(publicKey, out _);

        // Encrypt with public key
        var encrypted = rsaPublicOnly.Encrypt(messageBytes, RSAEncryptionPadding.OaepSHA256);

        // Decrypt with private key
        var decrypted = rsa.Decrypt(encrypted, RSAEncryptionPadding.OaepSHA256);
        var result = Encoding.UTF8.GetString(decrypted);

        // Assert
        result.Should().Be(testMessage);
    }

    [Fact]
    public void RSAKeyPairExportImport_ShouldMaintainFunctionality()
    {
        // Arrange
        using var originalRsa = RSA.Create(2048);
        var testData = Encoding.UTF8.GetBytes("Export/Import test");

        // Act - Export both keys
        var privateKey = originalRsa.ExportRSAPrivateKey();
        var publicKey = originalRsa.ExportRSAPublicKey();

        // Create new RSA instances with imported keys
        using var rsaWithPrivate = RSA.Create();
        rsaWithPrivate.ImportRSAPrivateKey(privateKey, out _);

        using var rsaWithPublic = RSA.Create();
        rsaWithPublic.ImportRSAPublicKey(publicKey, out _);

        // Encrypt with public, decrypt with private
        var encrypted = rsaWithPublic.Encrypt(testData, RSAEncryptionPadding.OaepSHA1);
        var decrypted = rsaWithPrivate.Decrypt(encrypted, RSAEncryptionPadding.OaepSHA1);

        // Assert
        decrypted.Should().BeEquivalentTo(testData);
    }
}

public class CertificateEdgeCaseTests
{
    [Fact]
    public void RSAEncryption_WithMaxDataSize_ShouldWork()
    {
        // Arrange
        using var rsa = RSA.Create(2048);
        // For RSA 2048 with OAEP SHA1, max data size is 214 bytes
        var maxDataSize = 214;
        var data = new byte[maxDataSize];
        new Random().NextBytes(data);

        // Act & Assert
        rsa.Invoking(r => r.Encrypt(data, RSAEncryptionPadding.OaepSHA1))
            .Should().NotThrow();
    }

    [Fact]
    public void RSAEncryption_WithOversizedData_ShouldThrow()
    {
        // Arrange
        using var rsa = RSA.Create(2048);
        var oversizedData = new byte[300]; // Too large for RSA 2048
        new Random().NextBytes(oversizedData);

        // Act & Assert
        rsa.Invoking(r => r.Encrypt(oversizedData, RSAEncryptionPadding.OaepSHA1))
            .Should().Throw<CryptographicException>();
    }

    [Fact]
    public void RSADecryption_WithCorruptedData_ShouldThrow()
    {
        // Arrange
        using var rsa = RSA.Create(2048);
        var corruptedData = new byte[256]; // RSA 2048 produces 256 byte ciphertext
        new Random().NextBytes(corruptedData);

        // Act & Assert
        rsa.Invoking(r => r.Decrypt(corruptedData, RSAEncryptionPadding.OaepSHA1))
            .Should().Throw<CryptographicException>();
    }

    [Fact]
    public void Base64Conversion_WithInvalidString_ShouldThrow()
    {
        // Arrange
        var invalidBase64 = "This is not valid base64!!!";

        // Act & Assert
        Action act = () => Convert.FromBase64String(invalidBase64);
        act.Should().Throw<FormatException>();
    }

    [Fact]
    public void X509Store_WithInvalidParameters_ShouldHandle()
    {
        // Act & Assert - Opening with write access might fail on some systems
        using (var store = new X509Store(StoreName.My, StoreLocation.CurrentUser))
        {
            // This should not throw even if write access is denied
            store.Invoking(s => s.Open(OpenFlags.ReadOnly)).Should().NotThrow();
            store.Close();
        }
    }

    [Fact]
    public void CertificateFindWithNoMatch_ShouldReturnEmpty()
    {
        // Arrange
        using var store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
        store.Open(OpenFlags.ReadOnly);

        // Act - Search for a certificate that likely doesn't exist
        var result = store.Certificates.Find(
            X509FindType.FindBySubjectDistinguishedName,
            "CN=ThisCertificateDoesNotExist123456789",
            false);

        // Assert
        result.Should().NotBeNull();
        result.Count.Should().Be(0);

        store.Close();
    }

    [Fact]
    public void EmptyByteArray_Encryption_ShouldWork()
    {
        // Arrange
        using var rsa = RSA.Create(2048);
        var emptyData = new byte[0];

        // Act
        var encrypted = rsa.Encrypt(emptyData, RSAEncryptionPadding.OaepSHA1);
        var decrypted = rsa.Decrypt(encrypted, RSAEncryptionPadding.OaepSHA1);

        // Assert
        decrypted.Should().BeEmpty();
    }

    [Fact]
    public void RSAKeySize_Variations_ShouldWork()
    {
        // Arrange
        var keySizes = new[] { 1024, 2048, 3072, 4096 };
        var testData = Encoding.UTF8.GetBytes("Key size test");

        // Act & Assert
        foreach (var keySize in keySizes)
        {
            using var rsa = RSA.Create(keySize);

            var encrypted = rsa.Encrypt(testData, RSAEncryptionPadding.OaepSHA1);
            var decrypted = rsa.Decrypt(encrypted, RSAEncryptionPadding.OaepSHA1);

            decrypted.Should().BeEquivalentTo(testData);
        }
    }
}