using FriendPeanut.Domain.Agriculture;
using Xunit;

namespace FriendPeanut.Domain.UnitTests.Agriculture;

/// <summary>
/// اختبارات تغطي الحالات الحدية، الرفض، والتحقق من الصحة 
/// وفقاً لمعيار Mandatory Test Cases Matrix (المعيار 17)
/// </summary>
public class SeasonEdgeCaseTests
{
    [Fact]
    public void Constructor_EmptyGuid_ThrowsArgumentException()
    {
        // التحقق من رفض المعرف الفارغ (Boundary/Negative Case)
        var exception = Assert.Throws<ArgumentException>(() => 
            new Season(Guid.Empty, "CODE", "Name", new DateOnly(2026, 1, 1)));
        
        Assert.Contains("Season ID cannot be empty", exception.Message);
    }

    [Fact]
    public void Constructor_EmptyOrWhitespaceCode_ThrowsArgumentException()
    {
        // التحقق من رفض الأكواد الفارغة
        Assert.Throws<ArgumentException>(() => 
            new Season(Guid.NewGuid(), "   ", "Name", new DateOnly(2026, 1, 1)));
    }

    [Fact]
    public void Activate_FromNonPlannedStatus_ThrowsInvalidOperationException()
    {
        // التحقق من منع الانتقال غير الصالح للحالة (State Transition Guard)
        var season = new Season(Guid.NewGuid(), "S2026", "موسم 2026", new DateOnly(2026, 4, 1));
        season.Activate(); // يصبح Active
        
        // محاولة التفعيل مرة أخرى يجب أن تفشل
        var exception = Assert.Throws<InvalidOperationException>(() => season.Activate());
        Assert.Contains("Cannot activate season in Active status", exception.Message);
    }

    [Fact]
    public void Close_EndDateBeforeStartDate_ThrowsArgumentException()
    {
        // التحقق من صحة منطق التواريخ (Business Rule Validation)
        var season = new Season(Guid.NewGuid(), "S2026", "موسم 2026", new DateOnly(2026, 4, 1));
        season.Activate();
        
        var exception = Assert.Throws<ArgumentException>(() => 
            season.Close(new DateOnly(2026, 1, 1)));
        
        Assert.Contains("End date cannot be before start date", exception.Message);
    }
}
