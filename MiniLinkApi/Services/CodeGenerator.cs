namespace MiniLinkApi.Services;

public static class CodeGenerator
{
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    public static string Generate(int length = 7)
    {
        // simple et suffisant pour mini-projet
        var rnd = Random.Shared;
        return new string(Enumerable.Range(0, length)
            .Select(_ => Alphabet[rnd.Next(Alphabet.Length)])
            .ToArray());
    }
}