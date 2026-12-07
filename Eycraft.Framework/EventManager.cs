using System;
using System.Collections.Generic;

namespace Eycraft.Framework;

public class EventManager
{
    private enum OperationType
    {
        Subscribe,
        Unsubscribe
    }

    private readonly record struct PendingOperation (OperationType Type, object Subscriber, string EventId, Delegate Handler);

    private readonly Dictionary<string, Dictionary<object, List<Delegate>>> _eventHandlers = [];

    private readonly List<PendingOperation> _pendingOperations = [];

    private int _dispatchDepth = 0;

    public void Subscribe (object subscriber, string eventId, Delegate handler)
    {
        if (_dispatchDepth > 0)
        {
            _pendingOperations.Add (new PendingOperation
            {
                Type = OperationType.Subscribe,
                Subscriber = subscriber,
                EventId = eventId,
                Handler = handler
            });

            return;
        }

        ApplySubscribe (subscriber, eventId, handler);
    }

    private void ApplySubscribe (object subscriber, string eventId, Delegate handler)
    {
        if (!_eventHandlers.TryGetValue (eventId, out Dictionary<object, List<Delegate>>? subscribers))
        {
            subscribers = [];
            _eventHandlers[eventId] = subscribers;
        }

        if (!subscribers.TryGetValue (subscriber, out List<Delegate>? handlers))
        {
            handlers = [];
            subscribers[subscriber] = handlers;
        }

        handlers.Add (handler);
    }

    public void Unsubscribe (object subscriber, string eventId, Delegate handler)
    {
        if (_dispatchDepth > 0)
        {
            _pendingOperations.Add (new PendingOperation
            {
                Type = OperationType.Unsubscribe,
                Subscriber = subscriber,
                EventId = eventId,
                Handler = handler
            });

            return;
        }

        ApplyUnsubscribe (subscriber, eventId, handler);
    }

    private void ApplyUnsubscribe (object subscriber, string eventId, Delegate handler)
    {
        if (!_eventHandlers.TryGetValue (eventId, out Dictionary<object, List<Delegate>>? subscribers))
        {
            return;
        }

        if (!subscribers.TryGetValue (subscriber, out List<Delegate>? handlers))
        {
            return;
        }

        handlers.Remove (handler);

        if (handlers.Count == 0)
        {
            subscribers.Remove (subscriber);

            if (subscribers.Count == 0)
            {
                _eventHandlers.Remove (eventId);
            }
        }
    }

    public void Dispatch (object publisher, string eventId)
    {
        Dispatch<Action> (publisher, eventId, handler => handler.Invoke ());
    }

    public void Dispatch<TArgs> (object publisher, string eventId, TArgs args)
    {
        Dispatch<Action<TArgs>> (publisher, eventId, handler => handler.Invoke (args));
    }

    private void Dispatch<TDelegate> (object publisher, string eventId, Action<TDelegate> action) where TDelegate : Delegate
    {
        if (!_eventHandlers.TryGetValue (eventId, out Dictionary<object, List<Delegate>>? subscribers))
        {
            return;
        }

        _dispatchDepth++;

        foreach ((object subscriber, List<Delegate>? handlers) in subscribers)
        {
            if (ReferenceEquals (subscriber, publisher))
            {
                continue;
            }

            foreach (Delegate handler in handlers)
            {
                if (handler is TDelegate typeHandler)
                {
                    action.Invoke (typeHandler);
                }
            }
        }

        _dispatchDepth--;

        if (_dispatchDepth == 0)
        {
            ApplyPendingOperations ();
        }
    }

    private void ApplyPendingOperations ()
    {
        foreach (PendingOperation operation in _pendingOperations)
        {
            switch (operation.Type)
            {
                case OperationType.Subscribe:
                    ApplySubscribe (operation.Subscriber, operation.EventId, operation.Handler);
                    break;
                case OperationType.Unsubscribe:
                    ApplyUnsubscribe (operation.Subscriber, operation.EventId, operation.Handler);
                    break;
            }
        }

        _pendingOperations.Clear ();
    }
}
