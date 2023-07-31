using System.Runtime.Serialization;

namespace Application.Common.Exceptions
{
    [Serializable]
    public class CloudinaryUploadException : Exception
    {
        public CloudinaryUploadException(string message)
            : base(message) { }

        protected CloudinaryUploadException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
        }
    }
}
