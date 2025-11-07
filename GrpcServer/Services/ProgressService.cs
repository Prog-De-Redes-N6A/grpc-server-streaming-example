using Grpc.Core;
using GrpcProgress;
namespace GrpcServer.Services
{
    public class ProgressService : progress.progressBase
    {
        private readonly ILogger<ProgressService> _logger;
        public ProgressService(ILogger<ProgressService> logger)
        {
            _logger = logger;
        }
        public override async Task ShowLiveProgress(Empty request, IServerStreamWriter<TimeLeft> responseStream, ServerCallContext context)
        {
            bool finished = false;
            while (!finished)
            {
                Monitor.Enter(ProgressConsole.locker);
                Monitor.Wait(ProgressConsole.locker);
                int progress = ProgressConsole.lastProgress;
                await responseStream.WriteAsync(new TimeLeft { MinutesLeft = progress });
                if (progress == 0)
                {
                    finished = true;
                }
                Monitor.Exit(ProgressConsole.locker);
            }
        }

    }
}
