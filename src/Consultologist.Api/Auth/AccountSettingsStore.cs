using Azure;
using Azure.Core;
using Azure.Data.Tables;
using Microsoft.Extensions.Configuration;

namespace Consultologist.Api.Auth;

public interface IAccountSettingsStore
{
    Task<AccountSetting?> GetAsync(string appUserId, string key, CancellationToken cancellationToken);
    Task SaveAsync(string appUserId, string key, string value, string contentType, CancellationToken cancellationToken);
    Task DeleteAsync(string appUserId, string key, CancellationToken cancellationToken);

    /// <summary>
    /// #559: the account's whole settings partition — a query, not a fixed
    /// key list, so keys from any era go too. Returns how many rows went.
    /// </summary>
    Task<int> DeleteAllAsync(string appUserId, CancellationToken cancellationToken);

    /// <summary>
    /// #1570 (ruling 5, D14): the setting with the table's ETag for it, for <see cref="SaveIfUnchangedAsync"/>; null when
    /// the account has none.
    /// </summary>
    Task<VersionedAccountSetting?> GetVersionedAsync(string appUserId, string key, CancellationToken cancellationToken);

    /// <summary>
    /// #1570 (ruling 5, D14): replaces the setting only while it is as <paramref name="etag"/> read it: the table's own
    /// conditional write (<c>If-Match</c>). False, nothing written, when it changed since (412) or is gone (404); any other
    /// fault is thrown.
    /// </summary>
    Task<bool> SaveIfUnchangedAsync(string appUserId, string key, string value, string contentType, string etag, CancellationToken cancellationToken);
}

public sealed class AccountSettingsStore : IAccountSettingsStore
{
    private const string AccountSettingsTableName = "AccountSettings";
    private readonly TableClient _settings;

    public AccountSettingsStore(IConfiguration configuration, TokenCredential credential)
        : this(StorageTables.CreateClient(configuration, credential, AccountSettingsTableName, "AccountStorage"))
    {
    }

    /// <summary>The store over <paramref name="settings"/>: the tests' seam.</summary>
    internal AccountSettingsStore(TableClient settings)
    {
        _settings = settings;
    }

    public async Task<AccountSetting?> GetAsync(string appUserId, string key, CancellationToken cancellationToken)
    {
        await EnsureTableAsync(cancellationToken);

        try
        {
            var response = await _settings.GetEntityAsync<AccountSettingEntity>(
                appUserId,
                key,
                cancellationToken: cancellationToken);

            var entity = response.Value;
            return new AccountSetting(entity.RowKey, entity.Value, entity.ContentType, entity.UpdatedAtUtc);
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            return null;
        }
    }

    public async Task<VersionedAccountSetting?> GetVersionedAsync(string appUserId, string key, CancellationToken cancellationToken)
    {
        await EnsureTableAsync(cancellationToken);

        try
        {
            var entity = (await _settings.GetEntityAsync<AccountSettingEntity>(appUserId, key, cancellationToken: cancellationToken)).Value;
            return new VersionedAccountSetting(
                new AccountSetting(entity.RowKey, entity.Value, entity.ContentType, entity.UpdatedAtUtc),
                entity.ETag.ToString());
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            return null;
        }
    }

    public async Task<bool> SaveIfUnchangedAsync(
        string appUserId,
        string key,
        string value,
        string contentType,
        string etag,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(etag);
        await EnsureTableAsync(cancellationToken);

        var entity = new AccountSettingEntity
        {
            PartitionKey = appUserId,
            RowKey = key,
            Value = value,
            ContentType = contentType,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };

        try
        {
            await _settings.UpdateEntityAsync(entity, new ETag(etag), TableUpdateMode.Replace, cancellationToken);
            return true;
        }
        catch (RequestFailedException ex) when (ex.Status is 412 or 404)
        {
            return false;
        }
    }

    public async Task SaveAsync(
        string appUserId,
        string key,
        string value,
        string contentType,
        CancellationToken cancellationToken)
    {
        await EnsureTableAsync(cancellationToken);

        var now = DateTimeOffset.UtcNow;
        var entity = new AccountSettingEntity
        {
            PartitionKey = appUserId,
            RowKey = key,
            Value = value,
            ContentType = contentType,
            UpdatedAtUtc = now
        };

        await _settings.UpsertEntityAsync(entity, TableUpdateMode.Replace, cancellationToken);
    }

    public async Task DeleteAsync(string appUserId, string key, CancellationToken cancellationToken)
    {
        await EnsureTableAsync(cancellationToken);

        try
        {
            await _settings.DeleteEntityAsync(appUserId, key, cancellationToken: cancellationToken);
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
        }
    }

    public async Task<int> DeleteAllAsync(string appUserId, CancellationToken cancellationToken)
    {
        await EnsureTableAsync(cancellationToken);

        var deleted = 0;
        var filter = TableClient.CreateQueryFilter($"PartitionKey eq {appUserId}");
        var batch = new List<TableTransactionAction>();
        await foreach (var entity in _settings.QueryAsync<TableEntity>(filter, select: new[] { "PartitionKey", "RowKey" }, cancellationToken: cancellationToken))
        {
            batch.Add(new TableTransactionAction(TableTransactionActionType.Delete, entity, ETag.All));
            if (batch.Count == 100)
            {
                await _settings.SubmitTransactionAsync(batch, cancellationToken);
                deleted += batch.Count;
                batch.Clear();
            }
        }

        if (batch.Count > 0)
        {
            await _settings.SubmitTransactionAsync(batch, cancellationToken);
            deleted += batch.Count;
        }

        return deleted;
    }

    private async Task EnsureTableAsync(CancellationToken cancellationToken)
    {
        await _settings.CreateIfNotExistsAsync(cancellationToken);
    }
}
