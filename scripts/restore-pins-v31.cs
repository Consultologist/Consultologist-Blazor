#!/usr/bin/env dotnet
#:project ../src/Consultologist.PackageFormat/Consultologist.PackageFormat.csproj

// The operator's restore of the pins the bulk publish moved to specVersion 31 (#1570, ruling 5; part 10 § 1.7).
//
// Usage:
//   ACCESS_TOKEN=<an operator account's bearer token> \
//   dotnet run -v q --file scripts/restore-pins-v31.cs -- <operator folder> --engine <url> [--write]
//
// Building this tool does not approve running it: the owner approves each production run.
//
// It reads, from the bulk publish's operator folder, pins-before-publish.json (each listed package's owner's pin as it was
// before the first publish, the exact version it resolved to, and the package's latest version) and
// bulk-publish-record.json; either missing, not reading, or written for another --engine stops it (exit 2), nothing sent.
// For each package of the record (its latest row), in its order, it reports one outcome. A package whose row is not
// "published" is "not published: <not migrated, would publish or unknown>" (an unknown one may have been published, its
// pin moved); a published row with no newVersion is "no 31 version recorded"; a package with no saved entry, or one that
// does not read, is "nothing saved"; one whose owner had no pin is "no pin was set"; one whose saved version is not the
// row's oldVersion (the version the engine migrated from), or whose row has no oldVersion, is "saved version differs
// from the version migrated", both kept in its row (savedVersion, migratedFrom): restoring to the version migrated
// instead is the owner's decision. None of these is sent. For every other package it asks the engine at <url> (its
// base, as https://<host>, or http:// only for localhost, 127.0.0.1 or [::1], since the token is sent to it; nothing
// else is called) to move the owner's pin from the 31 version the bulk publish gave it back to the exact version saved
// (POST <url>/api/Admin/RestorePin, one account a call): never latest or a name alone, which would now mean 31. Without
// --write it is a preview: the engine checks everything and writes nothing. The engine moves a pin only while it still
// names exactly that 31 version, in one conditional write, and answers "restored", "would restore", "changed" (a pin
// changed since, left alone, the pin found kept as foundPin) or "not restored: <reason>". It never changes a latest
// version, a published version or any other setting, and starts no job.
//
// After every row a --write run writes <operator folder>/restore-pins-record.json (each row: owner, name, oldPin, newPin,
// outcome, time) through a temporary file moved over it; a preview prints its rows and writes no record, so the last
// write run's results stay. An answer that does not come (a
// fault, a timeout, a lost answer) is "unknown: <fault>" and the run stops (exit 2): run it again, and the engine checks
// the pin before it writes, so a pin restored already is reported "restored". A rerun carries forward the earlier
// restored and unknown rows of the packages it did not ask for. It never writes pins-before-publish.json.
//
// To move forward to 31 again, rerun the bulk publish with --publish: it moves each pin to the version already migrated
// from it, and publishes nothing new.
//
// Exit codes: 0 every pin restored (or, without --write, would be; a package not published as not migrated or would
// publish, whose pin never moved, does not count); 1 a pin not restored (changed, not restored: <reason>, no pin was set,
// nothing saved, no 31 version recorded, saved version differs from the version migrated, not published: unknown);
// 2 usage, a file missing, not reading or of another engine, a record that cannot be written, or an unknown row.
// The logic is Consultologist.PackageFormat.RestorePinsScript, tested in tests/V31Publish/RestorePinsScriptTests.cs.

using Consultologist.PackageFormat;

var (arguments, usage) = RestorePinsScript.Parse(args);
if (arguments is null)
{
    Console.Error.WriteLine($"error: {usage}");
    Console.Error.WriteLine(RestorePinsScript.Usage);
    return RestorePinsScript.Fault;
}

using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
return await RestorePinsScript.RunAsync(
    arguments, http, Environment.GetEnvironmentVariable(RestorePinsScript.TokenVariable), TimeProvider.System, Console.Out, Console.Error);
