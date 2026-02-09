namespace PetitPotam.CSharp
{
    /// <summary>
    /// Result of a PetitPotam coercion attempt.
    /// </summary>
    public struct PetitPotamResult
    {
        /// <summary>True if the coercion succeeded (target attempted UNC and returned the expected error).</summary>
        public bool Success { get; }

        /// <summary>Win32/RPC error code returned, or -1 if the call threw (e.g. RPC failure).</summary>
        public int ErrorCode { get; }

        /// <summary>Optional short message for diagnostics.</summary>
        public string Message { get; }

        internal PetitPotamResult(bool success, int errorCode, string message = null)
        {
            Success = success;
            ErrorCode = errorCode;
            Message = message ?? "";
        }

        /// <summary>Creates a successful result.</summary>
        public static PetitPotamResult Ok() => new PetitPotamResult(true, 0);

        /// <summary>Creates a failed result with the given error code and optional message.</summary>
        public static PetitPotamResult Fail(int errorCode, string message = null) =>
            new PetitPotamResult(false, errorCode, message);
    }
}
