using System;
using NUnit.Framework;
using ScrewMan;

public class FieldTests
{
    [Test]
    public void ADesktopWindowGetsTheWideField()
    {
        var field = Field.Fit(1920, 1080);

        Assert.That((field.Tall, field.Width, field.Height), Is.EqualTo((false, 960f, 540f)));
    }

    [Test]
    public void APhoneGetsTheTallField()
    {
        var field = Field.Fit(390, 844);

        Assert.That((field.Tall, field.Width, field.Height), Is.EqualTo((true, 390f, 844f)));
    }

    [TestCase(844, 346)]
    [TestCase(844, 390)]
    [TestCase(667, 331)]
    public void APhoneHeldSidewaysGetsTheLowFieldAtFullSize(int width, int height)
    {
        var field = Field.Fit(width, height);

        Assert.That((field.Tall, field.Low), Is.EqualTo((false, true)));
        Assert.That(field.Width, Is.EqualTo(width).Within(0.01f));
        Assert.That(field.Height, Is.EqualTo(height).Within(0.01f));
    }

    [TestCase(1440, 900)]
    [TestCase(1000, 480)]
    [TestCase(390, 844)]
    public void OtherWindowsAreNotLow(int width, int height)
    {
        Assert.That(Field.Fit(width, height).Low, Is.False);
    }

    [TestCase(100, 1000)]
    [TestCase(3000, 400)]
    [TestCase(844, 200)]
    [TestCase(500, 500)]
    [TestCase(501, 500)]
    [TestCase(320, 460)]
    public void OddWindowsKeepAPlayableSize(int width, int height)
    {
        var field = Field.Fit(width, height);

        Assert.That(field.Width, Is.InRange(390f, 1200f));
        Assert.That(field.Height, Is.InRange(320f, 844f));
    }

    [Test]
    public void OnADesktopHeStandsWhereHeStoodIn2015AndTheTrackIsShownAtFullSize()
    {
        var field = Field.Fit(1920, 1080);

        // 34% of the way across, with the ground 21% up from the bottom.
        Assert.That(field.RunnerX, Is.EqualTo(326.4f).Within(0.01f));
        Assert.That(field.Rim, Is.EqualTo(426.6f).Within(0.01f));
        Assert.That(field.Zoom, Is.EqualTo(1f));
    }

    [TestCase(390, 844)]
    [TestCase(390, 664)]
    [TestCase(360, 740)]
    [TestCase(768, 1024)]
    [TestCase(1000, 740)]
    [TestCase(1440, 900)]
    [TestCase(1920, 1080)]
    [TestCase(3000, 400)]
    [TestCase(844, 390)]
    [TestCase(844, 346)]
    [TestCase(844, 296)]
    [TestCase(667, 331)]
    public void AtDoubleSpeedAnObstacleIsInSightForAtLeastOnePointTwoSeconds(int width, int height)
    {
        var field = Field.Fit(width, height);
        var ahead = (field.Width - field.RunnerX) / field.Zoom;

        // 0.896 units a second, 270 to the unit, twice.
        Assert.That(ahead / 483.84f, Is.GreaterThanOrEqualTo(1.2f));
    }

    [TestCase(390, 844)]
    [TestCase(390, 664)]
    [TestCase(1000, 740)]
    [TestCase(1920, 1080)]
    [TestCase(3000, 400)]
    [TestCase(844, 390)]
    [TestCase(844, 346)]
    [TestCase(844, 296)]
    [TestCase(667, 331)]
    public void TheTopOfTheDoubleJumpAndTheHighestPlankFitOnTheScreen(int width, int height)
    {
        var field = Field.Fit(width, height);
        // His head at the top of a double jump is 0.857 + 0.579 units up, and the highest plank ends at 1.142.
        field.Place(0f, 387.8f, out _, out var head, out _);
        field.Place(300f, 308.4f, out _, out var plank, out _);

        Assert.That(head, Is.GreaterThan(8f));
        Assert.That(plank, Is.GreaterThan(8f));
    }

    [Test]
    public void HeStaysInOnePlaceAndTheTrackComesToHimOverTheRim()
    {
        var field = Field.Fit(1920, 1080);
        field.Place(0f, 0f, out var x, out var y, out var turn);

        Assert.That(x, Is.EqualTo(field.RunnerX).Within(0.01f));
        // 153.6 to the left of the middle on a circle of radius 1536: 1536 - sqrt(1536^2 - 153.6^2) = 7.7.
        Assert.That(y, Is.EqualTo(field.Rim + 7.7f).Within(0.1f));
        // He leans back a little, because the rim still climbs where he is.
        Assert.That(turn, Is.InRange(-0.11f, -0.09f));
    }

    [Test]
    public void HeightPointsAwayFromTheMiddleOfTheDial()
    {
        var field = Field.Fit(390, 844);
        field.Place(100f, 0f, out var x, out var y, out _);
        field.Place(100f, 50f, out var highX, out var highY, out _);

        // The phone shows 600 of the track on the 319.8 that lie ahead of him, so 50 of the track are 26.65.
        Assert.That(Math.Sqrt((highX - x) * (highX - x) + (highY - y) * (highY - y)), Is.EqualTo(26.65).Within(0.01));
        Assert.That(highY, Is.LessThan(y));
    }

    [TestCase(390, 844)]
    [TestCase(390, 664)]
    [TestCase(1920, 1080)]
    [TestCase(3000, 400)]
    [TestCase(844, 390)]
    [TestCase(844, 296)]
    public void TheGroundIsInSightFromSideToSide(int width, int height)
    {
        var field = Field.Fit(width, height);
        for (var ahead = -900f; ahead < 1500f; ahead += 10f)
        {
            field.Place(ahead, 0f, out var x, out var y, out _);
            if (x >= 0f && x <= field.Width) Assert.That(y, Is.InRange(field.Rim - 0.01f, field.Height - 5f), $"at {ahead}");
        }
    }

    [TestCase(844, 346)]
    [TestCase(844, 390)]
    public void HeldSidewaysThePhoneShowsHimAtLeastAsLargeAsItDid(int width, int height)
    {
        // The wide field of 540 units used to shrink to the height of the phone.
        Assert.That(Field.Fit(width, height).Zoom, Is.GreaterThan(height / 540f * 0.98f));
    }
}
