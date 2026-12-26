using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using NSDeck.Core.Models;

namespace NSDeck.Core.Services;

public static class ZoneComparer
{
    public static IReadOnlyList<ZoneChange> Diff(
        IReadOnlyCollection<DnsRecord> original,
        IReadOnlyCollection<DnsRecord> current)
    {
        var changes = new List<ZoneChange>();
        var originalById = original.ToDictionary(record => record.LocalId);
        var currentById = current.ToDictionary(record => record.LocalId);

        foreach (var record in current)
        {
            if (!originalById.TryGetValue(record.LocalId, out var oldRecord))
            {
                changes.Add(new ZoneChange(ZoneChangeKind.Add, record.Clone()));
            }
            else if (!DnsRecord.ContentEquals(oldRecord, record))
            {
                changes.Add(new ZoneChange(ZoneChangeKind.Update, record.Clone(), oldRecord.Clone()));
            }
        }

        foreach (var record in original)
        {
            if (!currentById.ContainsKey(record.LocalId))
            {
                changes.Add(new ZoneChange(ZoneChangeKind.Delete, record.Clone(), record.Clone()));
            }
        }

        return changes
            .OrderBy(change => change.Record.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(change => change.Record.Type, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    // LocalId belongs to a single provider read. Reattach saved edits to that read
    // before diffing, including when several values share a provider record-set ID.
    public static IReadOnlyList<DnsRecord> ReconcileForRestore(
        IReadOnlyList<DnsRecord> live,
        IReadOnlyList<DnsRecord> saved,
        IReadOnlyList<DnsRecord>? updateOriginals = null)
    {
        var originals = updateOriginals?.ToDictionary(r => r.LocalId);
        var byContent = live.Where(r => !r.IsReadOnly).GroupBy(CanonicalRecord)
            .ToDictionary(g => g.Key, g => new Queue<DnsRecord>(g));
        var matched = new Dictionary<Guid, DnsRecord>();
        var unmatched = new List<DnsRecord>();
        foreach (var record in saved.Where(r => !r.IsReadOnly))
        {
            var before = originals?.GetValueOrDefault(record.LocalId) ?? record;
            if (byContent.TryGetValue(CanonicalRecord(before), out var candidates) && candidates.TryDequeue(out var current))
                matched.Add(current.LocalId, before == record ? current : WithIdentity(record, current));
            else
                unmatched.Add(record);
        }

        // Older drafts and snapshots lack the original side of an update. Only
        // infer an update when exactly one unmatched value remains on each side.
        if (originals is null)
        {
            static (string, string) SetKey(DnsRecord r) => (r.Name.ToLowerInvariant(), r.Type.ToUpperInvariant());
            var remaining = live.Where(r => !r.IsReadOnly && !matched.ContainsKey(r.LocalId)).ToLookup(SetKey);
            var updates = new HashSet<DnsRecord>();
            foreach (var group in unmatched.GroupBy(SetKey))
            {
                var candidates = remaining[group.Key];
                if (group.Count() != 1 || candidates.Count() != 1) continue;
                var current = candidates.Single();
                var record = group.Single();
                if (current.ProviderRecordId != record.ProviderRecordId) continue;
                matched.Add(current.LocalId, WithIdentity(record, current));
                updates.Add(record);
            }
            unmatched.RemoveAll(updates.Contains);
        }

        var result = live.Where(r => r.IsReadOnly || matched.ContainsKey(r.LocalId))
            .Select(r => r.IsReadOnly ? r : matched[r.LocalId]).ToList();
        result.AddRange(unmatched.Select(r => WithIdentity(r, null)));
        return result;

        static DnsRecord WithIdentity(DnsRecord saved, DnsRecord? current) => new()
        {
            LocalId = current?.LocalId ?? Guid.NewGuid(),
            ProviderRecordId = current?.ProviderRecordId,
            ProviderMetadata = saved.ProviderMetadata,
            Name = saved.Name, Type = saved.Type, Value = saved.Value,
            TtlSeconds = saved.TtlSeconds, Priority = saved.Priority
        };
    }

    public static string Fingerprint(IEnumerable<DnsRecord> records, bool includeTransient = false)
    {
        var canonical = records
            .Where(record => includeTransient || !record.IsReadOnly || record.Type.ToUpperInvariant() is not ("SOA" or "RRSIG" or "NSEC" or "NSEC3"))
            .Select(CanonicalRecord)
            .OrderBy(value => value, StringComparer.Ordinal)
            .ToArray();

        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('\n', canonical)));
        return Convert.ToHexString(bytes);
    }

    private static string CanonicalRecord(DnsRecord record) => JsonSerializer.Serialize(new object[] {
        record.Name.Trim().ToLowerInvariant(),
        record.Type.Trim().ToUpperInvariant(),
        DnsRecordSemantics.CanonicalValue(record),
        record.TtlSeconds,
        record.Priority?.ToString() ?? string.Empty,
        record.IsReadOnly && record.Type.ToUpperInvariant() is "SOA" or "RRSIG" or "NSEC" or "NSEC3" ? "" : DnsRecordSemantics.CanonicalMetadata(record.ProviderMetadata),
        record.IsReadOnly });
}
