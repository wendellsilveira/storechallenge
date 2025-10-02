using MediatR;
using StoreChallenge.Domain.Entities;
using StoreChallenge.Domain.Interfaces;

namespace StoreChallenge.Application.Customers.Commands
{
    public class UpdateCustomerCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateCustomerCommand, Customer>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Customer> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            var existing = await _unitOfWork.CustomerRepository.GetCustomerById(request.Id) ?? throw new InvalidOperationException("Não encontrado");

            existing.Update(request.Name, request.Email, request.Phone);

            _unitOfWork.CustomerRepository.UpdateCustomer(existing);

            await _unitOfWork.CommitAsync();

            return existing;
        }
    }
}
