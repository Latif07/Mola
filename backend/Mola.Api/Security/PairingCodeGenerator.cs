using System.Security.Cryptography;

namespace Mola.Api.Security;

public class PairingCodeGenerator
{
    // 6 digits from a cryptographic RNG. Virtual so tests can force collisions.
    public virtual string Next() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
}
