using SharedKernel;

namespace Content.Domain;

public static class ContentErrors
{
    public static readonly Error ForbiddenContent = new(
        ErrorType.Forbidden, "content.forbidden_content", "This content is not allowed.");
}
