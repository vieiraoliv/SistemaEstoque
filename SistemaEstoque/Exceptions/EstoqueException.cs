namespace SistemaEstoque.Exceptions
{
    public class EstoqueException : Exception
    {
        public EstoqueException(string message) : base(message)
        {
        }

        public EstoqueException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}