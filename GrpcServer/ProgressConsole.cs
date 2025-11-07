namespace GrpcServer
{
    public class ProgressConsole
    {
        public static int lastProgress = 1;
        public static object locker = new object();
        public static void StartProgress()
        {
            while (lastProgress > 0)
            {
                Console.WriteLine("How many minutes remaining?");
                string minutes_left = Console.ReadLine();
                int progress = Convert.ToInt32(minutes_left);
                lock (locker)
                {
                    lastProgress = progress;
                    Monitor.PulseAll(locker);
                }

            }
            Console.WriteLine("Finish! Press Enter to exit");
            Console.ReadKey();
        }
    }
}
