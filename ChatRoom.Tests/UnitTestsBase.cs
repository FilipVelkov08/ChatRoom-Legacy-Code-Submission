using ChatRoom.Data;
using ChatRoom.Tests.Common;
using NUnit.Framework;

namespace ChatRoom.Tests;

public abstract class UnitTestsBase
{
    protected TestDb testDb = null!;
    protected ApplicationDbContext dbContext = null!;

    [SetUp]
    public async Task SetUpBaseAsync()
    {
        testDb = new TestDb();
        await testDb.InitializeAsync();
        dbContext = testDb.CreateDbContext();
    }

    [TearDown]
    public async Task TearDownBaseAsync()
    {
        await dbContext.DisposeAsync();
    }
}
