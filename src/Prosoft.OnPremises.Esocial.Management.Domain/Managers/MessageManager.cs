namespace Prosoft.OnPremises.Esocial.Management.Domain.Domain.Managers
{
    using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Managers;
    using System;
    using System.Collections.Concurrent;
    using System.Threading;
    using System.Threading.Tasks;

    public class MessageManager : IMessageManager
    {
        private readonly ConcurrentQueue<(bool, Guid)> messageQueue;

        private readonly ManualResetEventSlim messageReceivedEvent;

        private bool isRunning = true;

        public MessageManager()
        {
            messageQueue = new ConcurrentQueue<(bool, Guid)>();
            messageReceivedEvent = new ManualResetEventSlim(false);
        }

        public void Edit(Guid id)
        {
            Show((true, id));
        }

        public void New()
        {
            Show((false, Guid.Empty));
        }

        public async void StartListener(Action<bool, Guid> message)
        {
            await Task.Run(() =>
            {
                while (isRunning)
                {
                    messageReceivedEvent.Wait();
                    if (messageQueue.TryDequeue(out (bool, Guid) reciver))
                    {
                        messageReceivedEvent.Reset();
                        (var edit, var guid) = reciver;
                        message(edit, guid);
                    }
                }
            });
        }

        public void StopListener()
        {
            isRunning = false;
            messageReceivedEvent.Set();
        }

        private void Show((bool, Guid) message)
        {
            messageQueue.Enqueue(message);
            messageReceivedEvent.Set();
        }
    }
}
