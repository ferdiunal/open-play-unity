using System;
using OpenPlay.Support;

namespace OpenPlay
{
    /// <summary>
    /// The single error type of the SDK.
    ///
    /// <para>An application decides on <see cref="Kind"/>, <see cref="Status"/> and <see cref="Code"/>; the raw response body, the request address, headers, tokens
    /// and the inner exception CHAIN never enter this type. The text fields (<see cref="Code"/>, <see cref="Operation"/>, <see cref="Reference"/>,
    /// <see cref="Reason"/>) are kept only when they match <c>[A-Za-z0-9._:-]{1,128}</c>, otherwise they are <c>null</c>. <see cref="Exception.Message"/> has a fixed format
    /// (<c>OpenPlay SDK: Kind (Status)</c>); <see cref="ToString"/> writes no stack trace and no inner exception.</para>
    /// </summary>
    public sealed class OpenPlayException : Exception
    {
        /// <summary>Creates the error object.</summary>
        /// <param name="kind">The fixed error category.</param>
        /// <param name="status">The real HTTP status code; <c>null</c> for a local or connection error.</param>
        /// <param name="attempts">The number of HTTP attempts actually made; 0 before anything was sent.</param>
        /// <param name="code">The server's machine code (for example <c>account_banned</c>); <c>null</c> if it does not match the pattern.</param>
        /// <param name="operation">A safe operation label (for example <c>auth.sign_in_email</c>); <c>null</c> if it does not match the pattern.</param>
        /// <param name="deliveryState">The delivery state of a mutation; <c>null</c> when the call is not a mutation.</param>
        /// <param name="reference">A result reference (it cannot carry a secret); <c>null</c> if it does not match the pattern.</param>
        /// <param name="reason">The server's machine reason (for example <c>insufficient_balance</c>); <c>null</c> if it does not match the pattern.</param>
        public OpenPlayException(
            ErrorKind kind,
            int? status = null,
            int attempts = 0,
            string code = null,
            string operation = null,
            DeliveryState? deliveryState = null,
            string reference = null,
            string reason = null)
            : base(FormatMessage(kind, status))
        {
            Kind = kind;
            Status = status;
            Attempts = attempts;
            Code = Guard.SafeMetadata(code);
            Operation = Guard.SafeMetadata(operation);
            DeliveryState = deliveryState;
            Reference = Guard.SafeMetadata(reference);
            Reason = Guard.SafeMetadata(reason);
        }

        /// <summary>The fixed error category.</summary>
        public ErrorKind Kind { get; }

        /// <summary>The real HTTP status code; <c>null</c> for a local or connection error.</summary>
        public int? Status { get; }

        /// <summary>The number of HTTP attempts actually made; 0 before anything was sent.</summary>
        public int Attempts { get; }

        /// <summary>The sanitized machine code, or <c>null</c>.</summary>
        public string Code { get; }

        /// <summary>The sanitized operation label, or <c>null</c>.</summary>
        public string Operation { get; }

        /// <summary>The delivery state of the mutation, or <c>null</c>.</summary>
        public DeliveryState? DeliveryState { get; }

        /// <summary>The sanitized result reference, or <c>null</c>.</summary>
        public string Reference { get; }

        /// <summary>The sanitized rejection reason, or <c>null</c>.</summary>
        public string Reason { get; }

        /// <summary>Whether the server understood the request and refused it for <paramref name="reason"/> (HTTP 422).</summary>
        /// <param name="reason">The machine reason, for example <c>room_full</c>.</param>
        /// <returns><c>true</c> when the server gave exactly this reason.</returns>
        public bool IsRejection(string reason)
        {
            return Status == 422 && reason != null && string.Equals(Reason, reason, StringComparison.Ordinal);
        }

        /// <summary>A one-line representation with only the category, status, code and operation (no stack trace and no inner exception).</summary>
        /// <returns>For example <c>OpenPlayException: kind=Http status=403 code=account_banned operation=auth.sign_in_email</c>.</returns>
        public override string ToString()
        {
            var text = "OpenPlayException: kind=" + Kind;
            if (Status.HasValue) text += " status=" + Status.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (Code != null) text += " code=" + Code;
            if (Operation != null) text += " operation=" + Operation;
            return text;
        }

        private static string FormatMessage(ErrorKind kind, int? status)
        {
            return status.HasValue
                ? "OpenPlay SDK: " + kind + " (" + status.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")"
                : "OpenPlay SDK: " + kind;
        }
    }
}
