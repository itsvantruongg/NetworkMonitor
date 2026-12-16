using System.Security.Cryptography;

namespace NetworkMonitor.Shared;

/// <summary>PBKDF2 password verifier and nonce proof. Plaintext passwords are never sent on the wire.</summary>
public static class CredentialCrypto
{
    public static (byte[] Verifier, byte[] Salt) CreateVerifier(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] verifier = Rfc2898DeriveBytes.Pbkdf2(password, salt, 150_000, HashAlgorithmName.SHA256, 32);
        return (verifier, salt);
    }

    public static byte[] DeriveVerifier(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, 150_000, HashAlgorithmName.SHA256, 32);

    public static byte[] CreateProof(byte[] verifier, byte[] nonce) => HMACSHA256.HashData(verifier, nonce);

    public static bool VerifyProof(byte[] verifier, byte[] nonce, byte[] proof)
    {
        byte[] expected = CreateProof(verifier, nonce);
        return proof.Length == expected.Length && CryptographicOperations.FixedTimeEquals(expected, proof);
    }
}
