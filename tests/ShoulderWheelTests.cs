using System.Numerics;
using PovPlus;
using Camera = FFXIVClientStructs.FFXIV.Client.Game.Camera;

internal static partial class Program
{
    private static void TestWheelPathLength()
    {
        foreach (var profile in new[]
        {
            new ShoulderProfile { MinDistance = .75f, MaxDistance = 1.05f, EndOffsetY = -1, WheelStep = .15f },
            new ShoulderProfile { MinDistance = 1, MaxDistance = 4, EndOffsetX = -4, WheelStep = .35f },
            new ShoulderProfile { MinDistance = 2, MaxDistance = 2, EndOffsetX = 2, EndOffsetY = -1 },
            new ShoulderProfile { MinDistance = 2, MaxDistance = 3, EndOffsetZ = -1, EndOffsetY = 1 },
            ShoulderProfile.Riding(),
            new ShoulderProfile { MinDistance = 1, MaxDistance = 3, EndOffsetZ = .5f, EndOffsetX = 1, EndOffsetY = -2 }
        })
        {
            var path = profile.Path;
            var zoom = new ShoulderZoom();
            zoom.Begin(path.Start.Z, path.Start.Z);
            Vector3 Scroll(float delta, int wheel, float extra = 0)
            {
                var input = zoom.WheelInput(profile, zoom.LastWritten + delta, wheel);
                zoom.Update(input, path.Start.Z, 20, path.Start.Z, path.End.Z, 1, extra);
                return profile.Path.At(zoom.Selected);
            }
            var step = profile.WheelStep;
            Check(Scroll(0, 1) == path.Start, "Scrolling over UI cannot change the camera without a native zoom event");
            var first = Scroll(.7f, -1);
            Check(Near(Vector3.Distance(first, path.Start), step), "Wheel moves one configured XYZ distance");
            var next = Scroll(.03f, -2);
            Check(Near(Vector3.Distance(first, next), 2 * step), "Two notches are independent of native Z speed");
            Check(Vector3.Distance(Scroll(-.12f, 240), first) < .0001f, "Reversing two raw wheel detents retraces the path");
            Check(Vector3.Distance(Scroll(1, -50), path.End) < .0001f, "Last partial notch lands on the far endpoint");
            Check(Vector3.Distance(Scroll(1, -1), path.End) < .0001f, "No overscroll at the far end");
            Check(Near(Vector3.Distance(Scroll(-.01f, 1), path.End), step), "The first inward notch moves immediately");
            Check(Vector3.Distance(Scroll(-1, 50), path.Start) < .0001f, "No overscroll at the near end");
            var inCombat = Scroll(0, 0, .6f);
            Check(Vector3.Distance(inCombat, path.Start) < .0001f, "Automatic zoom keeps the selected path position");
            Check(Near(Vector3.Distance(Scroll(.4f, -1, .6f), inCombat), step), "Combat offset is excluded from wheel travel");
            if (path.Planar)
            {
                var before = profile.PlanarProgress;
                zoom.Begin(path.Start.Z, path.Start.Z);
                zoom.WheelInput(profile, MathF.BitDecrement(path.Start.Z), 1);
                Check(before > 0 && Near(profile.PlanarProgress, 0), "Even at the native floor, a planar step can reverse");
            }
        }
        var locked = new ShoulderProfile { MinDistance = 1, MaxDistance = 1 };
        var fixedZoom = new ShoulderZoom();
        fixedZoom.Begin(1, 1);
        Check(fixedZoom.WheelInput(locked, 2, -1) == 1 && !fixedZoom.WheelUsed, "A zero-length path stays fixed");
        Check(Near(ShoulderZoom.Travel(-.05f, 0, .4f), -.05f), "Analog zoom is not quantized");
        Check(Near(ShoulderZoom.Travel(.1f, -1, float.NaN), ShoulderZoom.DefaultStep) &&
              Near(ShoulderZoom.Travel(-.1f, 1, 100), -ShoulderZoom.MaxStep), "Malformed steps are bounded");
        foreach (var fps in new[] { 30, 60, 144 })
        {
            var planar = new ShoulderProfile { MinDistance = 1, MaxDistance = 1, EndOffsetX = 1 };
            fixedZoom.Begin(1, 1);
            fixedZoom.WheelInput(planar, 1.5f, -1);
            var visible = fixedZoom.VisiblePath(planar.Path, 1f / fps);
            Check(visible.PlanarProgress > 0 && visible.PlanarProgress < planar.PlanarProgress &&
                visible == fixedZoom.VisiblePath(planar.Path, 0), "Planar wheel motion is eased only once per frame");
            for (int i = 1; i < fps; i++) visible = fixedZoom.VisiblePath(planar.Path, 1f / fps);
            Check(visible.PlanarProgress == planar.PlanarProgress, "Equal-depth zoom settles without a native Z change");
        }
    }

    private static void TestZoomCollision()
    {
        var camera = new Camera { Distance = 1.05f, InterpDistance = 1.05f };
        var motion = new ShoulderZoomMotion();
        float Sample(float actual, float selected)
        {
            camera.InterpDistance = actual;
            return motion.Sample(in camera, selected);
        }
        var path = new ShoulderProfile { MinDistance = .75f, MaxDistance = 1.05f, EndOffsetY = -1 }.Path;
        foreach (var actual in new[] { 1.05f, .8f, .94f, .74f, .5f, .95f, 1.05f })
            Check(path.At(Sample(actual, 1.05f)) == path.End && !motion.Pending,
                "Ground contact and release cannot restart a settled framing interpolation");

        camera.Distance = .75f;
        Check(Near(Sample(.9f, .75f), .9f) && motion.Pending, "Inward wheel progress follows native easing");
        Check(Near(Sample(.75f, .75f), .75f) && !motion.Pending, "Reaching the requested depth stops interpolation");
        camera.Distance = 1.05f;
        Check(Near(Sample(.84f, 1.05f), .84f), "Outward motion begins at the last selected position");
        for (int i = 0; i < 120; i++)
        {
            camera.Distance = 1.05f + .001f * (i % 5);
            foreach (var distance in new[] { .84f, .67f, .81f, .84f })
                Check(Near(Sample(distance, 1.05f), .84f), "Repeated ground contact cannot reverse or accumulate progress");
        }
        camera.Distance = 1.05f;
        Check(Near(Sample(.96f, 1.05f), .96f), "The orbit resumes beyond its previous high point");
        camera.Distance = .8f;
        Check(Near(Sample(.96f, .8f), .96f) && Near(Sample(.88f, .8f), .88f), "Reversing midway starts at the visible position");
        Check(Near(Sample(.6f, .8f), .8f) && !motion.Pending, "A collision cannot take framing past the wheel target");
        camera.Distance = 1.4f;
        Check(Near(Sample(.75f, .8f), .8f) && Near(Sample(1.4f, .8f), .8f), "Speed or combat changes alone do not retrigger framing");
    }

    private static void TestThirdPersonFov()
    {
        const float native = .78f;
        Check(ShoulderLens.BaseFov(native, false, 95) == native, "Third-person lens is opt-in");
        var custom = ShoulderLens.BaseFov(native, true, 90);
        Check(Near(custom, MathF.PI / 2), "Custom FOV uses degrees");
        Check(Near(ShoulderLens.Widen(custom, 1, 8), 98 * MathF.PI / 180), "Glide adds to the custom mounted FOV");
        Check(Near(ShoulderLens.BaseFov(native, true, -1), ShoulderLens.MinDegrees * MathF.PI / 180) &&
              Near(ShoulderLens.BaseFov(native, true, 200), ShoulderLens.MaxDegrees * MathF.PI / 180) &&
              Near(ShoulderLens.BaseFov(native, true, float.NaN), ShoulderLens.DefaultDegrees * MathF.PI / 180),
              "Corrupt angles cannot produce an invalid lens");
        var value = native;
        var owner = new CameraValueOverride();
        owner.Apply(ref value, custom);
        owner.Restore(ref value);
        Check(value == native, "The target FOV is scoped to rendering");
    }
}
