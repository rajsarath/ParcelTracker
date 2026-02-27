using System;
using System.Collections.Generic;
using System.Text;
using SharedKernel.Events;

namespace SharedKernel.Interfaces
{
    public interface IEventBus
    {
        Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default)
            where T : DomainEvent;
    }
}
