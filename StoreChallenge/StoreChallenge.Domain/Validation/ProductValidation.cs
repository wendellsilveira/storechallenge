namespace StoreChallenge.Domain.Validation
{
    //Valida regras de negócio
    public class ProductValidation(string error) : Exception(error)
    {
        public static void When(bool hasError, string error)
        {
            if (hasError)
            {
                throw new ProductValidation(error);
            }
        }
    }
}
