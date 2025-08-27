using System.Collections.Generic;
using System.IO;
using System.Text;

namespace GDevice.StompClient
{
    public class StompMessageSerializer
    {
        // Methods
        public StompMessage Deserialize(string message)
        {
            StringReader reader = new StringReader(message);
            string command = reader.ReadLine();
            Dictionary<string, string> headers = new Dictionary<string, string>();
            for (string str2 = reader.ReadLine(); !string.IsNullOrEmpty(str2); str2 = reader.ReadLine() ?? string.Empty)
            {
                char[] separator = new char[] { ':' };
                string[] strArray = str2.Split(separator);
                if (strArray.Length == 2)
                {
                    headers[strArray[0].Trim()] = strArray[1].Trim();
                }
            }
            char[] trimChars = new char[3];
            trimChars[0] = '\r';
            trimChars[1] = '\n';
            return new StompMessage(command, reader.ReadToEnd().TrimEnd(trimChars), headers);
        }

        public string Serialize(StompMessage message)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(message.Command + "\n");
            if (message.Headers != null)
            {
                foreach (KeyValuePair<string, string> pair in message.Headers)
                {
                    builder.Append(pair.Key + ":" + pair.Value + "\n");
                }
            }
            builder.Append("\n");
            builder.Append(message.Body);
            builder.Append('\0');
            return builder.ToString();
        }
    }

}
