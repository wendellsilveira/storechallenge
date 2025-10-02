using MediatR;
using StoreChallenge.Domain.Entities;
using StoreChallenge.Domain.Interfaces;

namespace StoreChallenge.Application.Customers.Commands
{
    public class DeleteCustomerCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteCustomerCommand, Customer>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Customer> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
        {
            var existing = await _unitOfWork.CustomerRepository.GetCustomerById(request.Id) ?? throw new InvalidOperationException("Não encontrado");

            await _unitOfWork.CustomerRepository.DeleteCustomer(request.Id);

            await _unitOfWork.CommitAsync();

            return existing;
        }
    }
}
