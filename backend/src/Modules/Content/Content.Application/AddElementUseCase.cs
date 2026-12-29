using Content.Domain;
using SharedKernel;

namespace Content.Application;

public sealed class AddElementUseCase(ITestElementRepository repository) : IUseCase<AddElementInput, VoidOutput>
{
    public async Task<Result<VoidOutput>> ExecuteAsync(AddElementInput input, CancellationToken token)
    {
        var testElement = TestElement.Create(input.Content);

        if (!testElement.IsSuccess)
        {
            return testElement.Error;
        }

        await repository.AddElement(testElement.Value, token);
        return new VoidOutput();
    }
}