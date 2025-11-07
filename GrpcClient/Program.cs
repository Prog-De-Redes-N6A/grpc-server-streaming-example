using Grpc.Core;
using Grpc.Net.Client;
using GrpcProgress;
namespace GrpcClient
{
    internal class Program
    {
        static async Task Main(string[] args)
        {

            using var channel = GrpcChannel.ForAddress("https://localhost:7250");
            var client = new progress.progressClient(channel);

            Console.WriteLine("Press enter to show live progress");
            Console.ReadKey();

            using var call = client.ShowLiveProgress(new Empty());
            Console.WriteLine("Starting receiving progress...");

            await foreach (var message in call.ResponseStream.ReadAllAsync())
            {
                Console.WriteLine($"Minutes left: {message.MinutesLeft}");
            }
        }
    }
}
