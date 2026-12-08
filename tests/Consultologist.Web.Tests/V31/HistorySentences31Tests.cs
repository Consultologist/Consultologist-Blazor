using Consultologist.Web.Services.Provenance.V31;

namespace Consultologist.Web.Tests.V31;

/// <summary>Task 14 (#1509): History's sentences, word for word.</summary>
public class HistorySentences31Tests
{
    [Fact]
    public void TheFixedSentences_AreTheRegistrysWords()
    {
        Assert.Equal("Delivering…", HistorySentences31.Delivering);
        Assert.Equal("Refused, not delivered", HistorySentences31.RefusedHeading);
        Assert.Equal("This job stopped before it finished, so it has no record. Run the workflow again.", HistorySentences31.Stopped);
        Assert.Equal("The text was deleted 7 days after the job finished. Its hash is kept.", HistorySentences31.TextDeleted);
        Assert.Equal("Part of this text comes from run facts, such as the date, so it differs from run to run.", HistorySentences31.RunFactsDiffer);
    }

    [Fact]
    public void UsedInARefusedDeliverable_NamesTheIds()
    {
        Assert.Equal("Used in a refused deliverable: note", HistorySentences31.UsedInARefusedDeliverable("note"));
        Assert.Equal("Used in a refused deliverable: a, b", HistorySentences31.UsedInARefusedDeliverable("a, b"));
    }

    [Fact]
    public void Blocked_SaysTheLabelAndTheStoredReasonWithoutItsPrefix()
    {
        Assert.Equal(
            "Consultation note was blocked: check 'coverage' failed (10 of 12 terms present).",
            HistorySentences31.Blocked("Consultation note", "blocked: check 'coverage' failed (10 of 12 terms present)"));
        Assert.Equal(
            "Consultation note was blocked: check 'coverage' could not run (the engine failed).",
            HistorySentences31.Blocked("Consultation note", "blocked: check 'coverage' could not run (the engine failed)"));
    }

    [Fact]
    public void Blocked_WithNoReason_StillSaysItWasBlocked()
    {
        Assert.Equal("Consultation note was blocked.", HistorySentences31.Blocked("Consultation note", null));
    }

    [Fact]
    public void CouldNotSend_NamesTheDestination() =>
        Assert.Equal("Couldn't send to email. Copy the note instead.", HistorySentences31.CouldNotSend("email"));

    [Fact]
    public void RunAgainLater_FollowsTheStoredError() =>
        Assert.Equal(
            "The model service stayed busy for 5 minutes. Run the workflow again later.",
            HistorySentences31.RunAgainLater("The model service stayed busy for 5 minutes."));

    [Theory]
    [InlineData("The model service stayed busy for 5 minutes.", "The model service stayed busy for 5 minutes. Run the workflow again later.")]
    [InlineData("The model service stayed busy for 5 minutes. Run the workflow again later.", "The model service stayed busy for 5 minutes. Run the workflow again later.")]
    [InlineData("The job didn't finish within 30 minutes.", "The job didn't finish within 30 minutes. Run the workflow again later.")]
    [InlineData("cancelled: the job didn't finish within 30 minutes", "cancelled: the job didn't finish within 30 minutes")]
    [InlineData("not run: beyond max 1", "not run: beyond max 1")]
    public void StateReason_IsAsStored_AndALimitsHalfIsFollowedByRunAgainLater(string stored, string shown) =>
        Assert.Equal(shown, HistorySentences31.StateReason(stored));

    [Theory]
    [InlineData("The model service timed out 5 times in a row.", "The model service timed out 5 times in a row. Run the workflow again later.")]
    [InlineData("The model service returned an error 5 times in a row.", "The model service returned an error 5 times in a row. Run the workflow again later.")]
    [InlineData("The model service couldn't be reached 5 times in a row.", "The model service couldn't be reached 5 times in a row. Run the workflow again later.")]
    [InlineData("The model service returned an error 5 times in a row. Run the workflow again later.", "The model service returned an error 5 times in a row. Run the workflow again later.")]
    public void StateReason_EachOfS09011sHalves_IsFollowedByRunAgainLater(string stored, string shown) =>
        Assert.Equal(shown, HistorySentences31.StateReason(stored));

    [Theory]
    [InlineData("access")]
    [InlineData("not-found")]
    [InlineData("filtered")]
    [InlineData("too-long")]
    [InlineData("rejected")]
    [InlineData("cut-off")]
    public void StateReason_AFailureNoRetryChanges_IsShownAsWritten(string kind)
    {
        // #1556 ruling 3 and #1560 ruling 1 (S09-020 to S09-025): five of the six end "Tell the operator.";
        // "Run the workflow again later." is never added to them
        var sentence = Consultologist.PackageFormat.V31.Run.RunSentences.ModelFailure(kind);

        Assert.Equal(sentence, HistorySentences31.StateReason(sentence));
        Assert.DoesNotContain("Run the workflow again later.", HistorySentences31.StateReason(sentence), StringComparison.Ordinal);
    }

    [Fact]
    public void StateReason_S09025_IsShownAsStored()
    {
        // #1560 ruling 1 (D1): a reply cut off at its length limit; nothing is added to its sentence
        const string sentence = "The model's reply for this step was cut off at its length limit. Tell the operator.";

        Assert.Equal(sentence, HistorySentences31.StateReason(sentence));
        Assert.Equal(sentence, Consultologist.PackageFormat.V31.Run.RunSentences.ModelFailure("cut-off"));
    }

    [Fact]
    public void MigratedFrom_NamesTheOldVersion() =>
        Assert.Equal("migrated by the operator from 30", HistorySentences31.MigratedFrom("30"));

    [Fact]
    public void NotSentToTheModel_ListsThePointers() =>
        Assert.Equal(
            "Not sent to the model: /properties/onset/format, /properties/site/format",
            HistorySentences31.NotSentToTheModel(["/properties/onset/format", "/properties/site/format"]));

    [Fact]
    public void ComputedFromModelText_ListsTheReads() =>
        Assert.Equal("computed from model text: node.draft", HistorySentences31.ComputedFromModelText(["node.draft"]));

    [Theory]
    [InlineData("delivering", "Delivering…")]
    [InlineData("Completed", "Completed")]
    [InlineData("Waiting for an update to finish", "Waiting for an update to finish")]
    [InlineData("Delivering", "Delivering")]
    public void AStatus_IsItsStoredWord_ButDelivering(string stored, string shown) =>
        Assert.Equal(shown, HistorySentences31.StatusText(stored));
}
