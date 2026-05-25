using Apps.Template.Api.Common.Errors;
using Apps.Template.Api.Common.Exceptions;

namespace Apps.Template.Api.Business.Contracts
{
    /// <summary>
    /// Controller
    ///  → Interactor.HandleAsync()
    ///  → Validator.ValidateAsync()
    ///  → InputPort.ExecuteAsync()
    ///  → Service / Rules / Repository
    ///  → OutputDTO
    /// </summary>
    /// <typeparam name="TInput"></typeparam>
    /// <typeparam name="TOutput"></typeparam>
    public abstract class Interactor<TInput, TOutput>
        where TInput : IRequest<TOutput>
        where TOutput : IOutputDTO
    {
        private readonly IRequestValidator<TInput, TOutput> _validator;
        private readonly IInputPort<TInput, TOutput> _inputPort;

        protected Interactor(
            IRequestValidator<TInput, TOutput> validator,
            IInputPort<TInput, TOutput> inputPort)
        {
            _validator = validator;
            _inputPort = inputPort;
        }

        public virtual async Task<TOutput> HandleAsync(TInput input, 
            CancellationToken cancellationToken = default)
        {

            if (input is null)
            {
                throw new BusinessException(
                    ErrorCodes.ValidationError,
                    "El request no puede ser nulo.");
            }

            var errors = await _validator.ValidateAsync(input, cancellationToken);

            if (errors.Any())
            {
                throw new BusinessException(
                    ErrorCodes.ValidationError, 
                    string.Join(" | ", errors));
            }

            return await _inputPort.ExecuteAsync(input, cancellationToken);
        }
    }
}
