using System;

public class DocumentNonTrouveException : Exception
{
    public DocumentNonTrouveException() { }

    public DocumentNonTrouveException(string message) 
        : base(message) { }

    public DocumentNonTrouveException(string message, Exception inner) 
        : base(message, inner) { }
}
