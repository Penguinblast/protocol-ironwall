using System;
using IronWall;

static class GestureTests
{
    static int count;
    static void Check(bool ok, string title)
    {
        if (!ok) throw new Exception(title);
        count++;
    }

    public static void Main()
    {
        var mouse = new ButtonOwners();
        Check(mouse.Set(1, true), "first grip");
        Check(!mouse.Set(1, true), "repeat grip");
        Check(!mouse.Set(2, true), "overlap");
        Check(!mouse.Set(1, false) && mouse.Held, "pinch still held");
        Check(mouse.Set(2, false) && !mouse.Held, "last hand releases");
        Check(!mouse.Set(2, false), "duplicate release");

        var push = new TwoHandStroke(.12f, .3f);
        Check(!push.Sample(0, 0, 0), "baseline");
        Check(!push.Sample(.2f, .1f, .1f), "only one hand");
        Check(push.Sample(.2f, .2f, .1f), "paired push");
        Check(!push.Sample(.2f, .2f, .01f), "no retrigger");
        Check(!push.Sample(.5f, .5f, .31f), "expired");
        push.Reset();
        Check(!push.Sample(.9f, .9f, .01f), "reacquisition");
        Check(CursorMap.Axis(0, 1, 1, 0, true) == .5f, "empty range");
        Check(CursorMap.Axis(-9, 0, 1, .1f, false) == .1f, "left clamp");
        Check(CursorMap.Axis(4, 0, 1, .1f, true) == .1f, "inverted clamp");
        Console.WriteLine("PASS: " + count + " gesture checks");
    }
}
