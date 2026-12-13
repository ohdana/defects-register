namespace DefectsRegister.Domain.Tests;

public class AppInfoTests
{
    [Fact]
    public void Name_is_defects_register()
    {
        Assert.Equal("Defects Register", "AppInfo.Name");
    }
}