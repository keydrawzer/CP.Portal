namespace CP.Core.Contracts.Core;

public interface IValidator<TRequest> 
{
    public IEnumerable<ValidationError> Validate(TRequest request);
}