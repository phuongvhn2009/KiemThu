using NUnit.Framework;

namespace QuanLySanBai.Tests.Utilities;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class TestMetaAttribute : PropertyAttribute
{
    public const string KeyMaTc = "MaTC";
    public const string KeyModule = "Module";
    public const string KeyUseCase = "UseCase";
    public const string KeyTestType = "TestType";
    public const string KeyPriority = "Priority";
    public const string KeyPrecondition = "Precondition";
    public const string KeySteps = "Steps";
    public const string KeyTestData = "TestData";
    public const string KeyExpected = "ExpectedResult";
    public const string KeyRequirement = "Requirement";

    public TestMetaAttribute(
        string maTc,
        string module,
        string useCase,
        string testType,
        string priority,
        string precondition,
        string steps,
        string testData,
        string expectedResult,
        string requirement = "")
    {
        Properties.Set(KeyMaTc, maTc);
        Properties.Set(KeyModule, module);
        Properties.Set(KeyUseCase, useCase);
        Properties.Set(KeyTestType, testType);
        Properties.Set(KeyPriority, priority);
        Properties.Set(KeyPrecondition, precondition);
        Properties.Set(KeySteps, steps);
        Properties.Set(KeyTestData, testData);
        Properties.Set(KeyExpected, expectedResult);
        Properties.Set(KeyRequirement, requirement);
    }
}
