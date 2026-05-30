namespace UsersManagementMicroServiceApiNet.Domain;

public class HashResult
{
    public string Hash { get; set; } = string.Empty;
    public byte[] Salt { get; set; } = Array.Empty<byte>();
}
