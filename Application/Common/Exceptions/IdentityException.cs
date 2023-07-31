using System.Runtime.Serialization;

using Microsoft.AspNetCore.Identity;

namespace Application.Common.Exceptions
{
    [Serializable]
    public class IdentityException : Exception
    {
        public List<IdentityError> Errors { get; }
        private const string _defaultMessage = "Identity Exception";

        public IdentityException(List<IdentityError> errors)
            : base(_defaultMessage)
        {
            Errors = errors;
        }

        public IdentityException(string message, List<IdentityError> errors)
            : base(message)
        {
            Errors = errors;
        }

        public IdentityException(
            string message,
            List<IdentityError> errors,
            Exception innerException
        )
            : base(message, innerException)
        {
            Errors = errors;
        }

        protected IdentityException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            Errors =
                (List<IdentityError>)info.GetValue(nameof(Errors), typeof(List<IdentityError>));
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);

            info.AddValue(nameof(Errors), Errors, typeof(List<IdentityError>));
        }
    }
}
