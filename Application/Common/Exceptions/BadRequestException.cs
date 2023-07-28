using System.Runtime.Serialization;

namespace Application.Common.Exceptions
{
    [Serializable]
    public class BadRequestException : Exception
    {
        private const string _defaultMessage = "Bad request exception";

        public BadRequestException()
            : base(_defaultMessage) { }

        public BadRequestException(string message)
            : base(message) { }

        public BadRequestException(string message, Exception innerException)
            : base(message, innerException) { }

        protected BadRequestException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
        }
    }
}
