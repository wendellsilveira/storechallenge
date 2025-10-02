namespace StoreChallenge.Domain.Validation
{
    //Valida regras de negócio
    public class CustomerValidation(string error) : Exception(error)
    {
        public static void When(bool hasError, string error)
        {
            if (hasError)
            {
                throw new CustomerValidation(error);
            }
        }
    }
}
