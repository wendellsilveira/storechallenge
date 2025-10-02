namespace StoreChallenge.Domain.Validation
{
    //Valida regras de negócio
    public class OrderValidation(string error) : Exception(error)
    {
        public static void When(bool hasError, string error)
        {
            if (hasError)
            {
                throw new OrderValidation(error);
            }
        }
    }
}
