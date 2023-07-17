using System;
using System.Runtime.Serialization;


namespace Application.Common.Exceptions
{
    [Serializable]
    public class NotFoundException : Exception, ISerializable
    {
        private const string DefaultMessage = "The requested resource was not found.";

        public NotFoundException(string name, object key) : base($"{name} ({key}) was not found.")
        {
        }

        public NotFoundException() : base(DefaultMessage)
        {
        }

        public NotFoundException(string message) : base(message)
        {
        }

        public NotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected NotFoundException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
        }
    }
}
