using VCMessaging.Application.Exceptions;
using VCMessaging.Application.Services;
using VCMessaging.Domain.Entities;

namespace VCMessaging.Tests.Services;

public class TemplateProcessorTests
{
    private static readonly Customer Customer = new()
    {
        CreditNumber = "CUS-10001",
        Name = "Dawood Ahmed",
        PhoneNumber = "+4415251122333",
        Amount = 110.50m,
        DueDate = new DateOnly(2026, 12, 13)
    };

    [Fact]
    public void Processor_TextWithoutPlaceholders_Unchanged()
    {
        var result = TemplateProcessor.Process("Hi... There is no change", Customer);

        Assert.Equal("Hi... There is no change", result);
    }

    [Fact]
    public void Processor_Replace_All_Placeholders()
    {
        var result = TemplateProcessor.Process(
            "{CreditNumber}: Dear {Name}, your montly installment is {Amount} by {DueDate}.", Customer);

        Assert.Equal("CUS-10001: Dear Dawood Ahmed, your montly installment is 110,50 € by 13.12.2026.", result);
    }


    [Theory]
    [InlineData("Hi {Credit number}")]
    [InlineData("Hi {Unsupported}")]
    public void Process_UnsupportedPlaceholder_Throws(string templateBody)
    {
        Assert.Throws<TemplateProcessorException>(() => TemplateProcessor.Process(templateBody, Customer));
    }
}