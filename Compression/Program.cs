namespace Compression
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string value = Console.ReadLine();
            string compressionValue = StringCompressionManager.Compression(value);
            Console.WriteLine($"Компрессия: {compressionValue}\n" +
                $"Декомпрессия: {StringCompressionManager.Decompression(compressionValue)}");

        }
    }
}
