using System;

namespace GDevice.StompClient
{
    public class Subscriber
    {
        // Methods
        public Subscriber(EventHandler<object> handler, Type bodyType)
        {
            this.Handler = handler;
            this.BodyType = bodyType;
        }

        // Properties
        public EventHandler<object> Handler { get; }

        public Type BodyType { get; }
    }



}
