using System.Collections.Generic;

namespace GDevice.StompClient
{
    public class StompMessage
    {
        // Methods
        public StompMessage(string command) : this(command, string.Empty)
        {
        }

        public StompMessage(string command, IDictionary<string, string> headers) : this(command, string.Empty, headers)
        {
        }

        public StompMessage(string command, string body) : this(command, body, new Dictionary<string, string>())
        {
        }

        public StompMessage(string command, string body, IDictionary<string, string> headers)
        {
            this.Command = command;
            this.Body = body;
            this.Headers = headers;
        }

        // Properties
        public IDictionary<string, string> Headers { get; }

        public string Body { get; }

        public string Command { get; }

        public string this[string header]
        {
            get =>
                this.Headers.ContainsKey(header) ? this.Headers[header] : string.Empty;
            set =>
                this.Headers[header] = value;
        }
    }



}
