using Azure;
using Azure.Data.Tables;
using Consultologist.Api.Auth;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Consultologist.Api.Tests;

/// <summary>
/// #1570 (ruling 5, D14): the account settings' conditional write, over a substituted table: a setting is read with the
/// table's ETag, and replaced only with <c>If-Match</c> on it; the table's 412 (changed since) or 404 (gone) is false,
/// nothing written, and any other fault is thrown.
/// </summary>
public class AccountSettingsStoreTests
{
    private const string Owner = "0123456789abcdef0123456789abcdef";
    private const string Key = "consult.workflowPackage";
    private const string Read = "W/\"datetime'2026-12-01T09%3A30%3A00.0000000Z'\"";

    private readonly TableClient _table = Substitute.For<TableClient>();

    private AccountSettingsStore Store() => new(_table);

    [Fact]
    public async Task AVersionedRead_GivesTheTablesETag()
    {
        var entity = new AccountSettingEntity
        {
            PartitionKey = Owner, RowKey = Key, Value = "acct-0123456789ab-letters@v2026.12.1", ContentType = "text/plain", ETag = new ETag(Read),
        };
        _table.GetEntityAsync<AccountSettingEntity>(Owner, Key, Arg.Any<IEnumerable<string>?>(), Arg.Any<CancellationToken>())
            .Returns(Response.FromValue(entity, Substitute.For<Response>()));

        var read = await Store().GetVersionedAsync(Owner, Key, CancellationToken.None);

        Assert.Equal(Read, read!.ETag);
        Assert.Equal("acct-0123456789ab-letters@v2026.12.1", read.Setting.Value);
    }

    [Fact]
    public async Task AVersionedRead_OfNoSetting_IsNull()
    {
        _table.GetEntityAsync<AccountSettingEntity>(Owner, Key, Arg.Any<IEnumerable<string>?>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new RequestFailedException(404, "Not Found"));

        Assert.Null(await Store().GetVersionedAsync(Owner, Key, CancellationToken.None));
    }

    [Fact]
    public async Task AWriteAtTheETagRead_ReplacesWithIfMatch()
    {
        Assert.True(await Store().SaveIfUnchangedAsync(Owner, Key, "acct-0123456789ab-letters@v2026.11.3", "text/plain", Read, CancellationToken.None));

        await _table.Received(1).UpdateEntityAsync(
            Arg.Is<AccountSettingEntity>(e => e.PartitionKey == Owner && e.RowKey == Key && e.Value == "acct-0123456789ab-letters@v2026.11.3"),
            new ETag(Read), TableUpdateMode.Replace, Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(412)]
    [InlineData(404)]
    public async Task AWriteWithAStaleETag_WritesNothing_AndAnswersFalse(int status)
    {
        _table.UpdateEntityAsync(Arg.Any<AccountSettingEntity>(), Arg.Any<ETag>(), Arg.Any<TableUpdateMode>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new RequestFailedException(status, "Refused"));

        Assert.False(await Store().SaveIfUnchangedAsync(Owner, Key, "acct-0123456789ab-letters@v2026.11.3", "text/plain", Read, CancellationToken.None));

        // never the unconditional write
        await _table.DidNotReceiveWithAnyArgs().UpsertEntityAsync(default(AccountSettingEntity)!, default, default);
    }

    [Fact]
    public async Task AnyOtherFault_IsThrown()
    {
        _table.UpdateEntityAsync(Arg.Any<AccountSettingEntity>(), Arg.Any<ETag>(), Arg.Any<TableUpdateMode>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new RequestFailedException(503, "Unavailable"));

        await Assert.ThrowsAsync<RequestFailedException>(() =>
            Store().SaveIfUnchangedAsync(Owner, Key, "acct-0123456789ab-letters@v2026.11.3", "text/plain", Read, CancellationToken.None));
    }
}
