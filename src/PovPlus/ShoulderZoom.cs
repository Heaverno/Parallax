using System;
using Camera = FFXIVClientStructs.FFXIV.Client.Game.Camera;

namespace PovPlus;

// Distance is the orbit request, InterpDistance also reacts to obstructions.
// Track wheel framing separately so collision cannot drive the pivot in a loop.
internal struct ShoulderZoomMotion
{
    private float depth, target, orbitTarget, lastOrbit, progressOrbit;
    internal readonly bool Pending => depth != target;

    internal float Sample(in Camera camera, float selected)
    {
        var next = camera.InterpDistance;
        if (!float.IsFinite(next) || next <= 0 || !float.IsFinite(camera.Distance))
            return lastOrbit == 0 ? selected : depth;

        if (lastOrbit == 0) depth = selected;
        if (target != selected || (orbitTarget - progressOrbit) * (camera.Distance - progressOrbit) < 0)
        {
            // Start a new segment from the visible pose, including on a reversal.
            // Changing speed in the same direction must not reset progress.
            target = selected;
            progressOrbit = lastOrbit;
        }
        orbitTarget = camera.Distance;
        lastOrbit = next;
        if (!Pending) return depth;

        // Count only new progress towards the orbit target. A collision may
        // shorten and restore the same stretch repeatedly during a wheel step.
        var remaining = orbitTarget - progressOrbit;
        if (MathF.Abs(remaining) <= 0.00001f || MathF.Abs(orbitTarget - next) <= 0.00001f)
            return depth = target;
        var fraction = (next - progressOrbit) / remaining;
        if (fraction <= 0) return depth;
        progressOrbit = next;
        return depth = fraction >= 1 ? target : float.Lerp(depth, target, fraction);
    }
}

internal sealed class ShoulderZoom
{
    internal const float SliderMin = 0.25f, SliderMax = 10, DefaultMin = 1.5f, DefaultMax = 4;
    internal const float MinStep = 0.01f, MaxStep = 2, DefaultStep = 0.25f;
    internal float Selected { get; private set; }
    internal float FramingTarget { get; private set; }
    private float original, lastWritten;
    private float? planarProgress;
    internal float LastWritten => lastWritten;
    internal bool WheelUsed { get; private set; }

    // Keep the native input and collision solvers working in physical distance,
    // including when the shoulder slider goes below the ordinary orbit minimum.
    internal static void ApplyFloor(ref CameraValueOverride owned, ref float nativeMin, float userMin)
    {
        var ordinaryMin = owned.Underlying(nativeMin);
        if (userMin < ordinaryMin) owned.Apply(ref nativeMin, userMin);
        else owned.Restore(ref nativeMin);
    }

    internal static (float Min, float Max) Range(float min, float max)
    {
        min = ShoulderRig.Bound(min, SliderMin, SliderMax, DefaultMin);
        max = ShoulderRig.Bound(max, SliderMin, SliderMax, DefaultMax);
        return (Math.Min(min, max), Math.Max(min, max));
    }

    internal void Begin(float thirdPerson, float remembered)
    {
        original = lastWritten = thirdPerson;
        FramingTarget = Selected = ShoulderRig.Bound(remembered, SliderMin, SliderMax, ShoulderRig.DefaultDistance);
        planarProgress = null;
        WheelUsed = false;
    }

    // A pure XY wheel move has no native depth animation to follow. Ease only
    // a new manual target, independently of any orbit changes caused by terrain.
    internal ShoulderPath VisiblePath(ShoulderPath path, float dt)
    {
        if (!path.Planar)
        {
            planarProgress = null;
            return path;
        }
        var visible = planarProgress ?? path.PlanarProgress;
        if (visible != path.PlanarProgress)
        {
            visible = float.Lerp(visible, path.PlanarProgress, 1 - MathF.Exp(-dt / .06f));
            if (MathF.Abs(visible - path.PlanarProgress) < .0001f) visible = path.PlanarProgress;
        }
        planarProgress = visible;
        return path with { PlanarProgress = visible };
    }

    internal static float PhysicalDistance(float baseDistance, float offset) => Math.Max(SliderMin, baseDistance + offset);

    internal static float SanitizeStep(float step) => ShoulderRig.Bound(step, MinStep, MaxStep, DefaultStep);

    // Require a change accepted by the game's input handler. Native direction
    // respects inverted scrolling. Keep continuous keyboard/gamepad input analog.
    internal static float Travel(float nativeDelta, int wheel, float step)
    {
        if (nativeDelta == 0 || wheel == 0) return nativeDelta;
        var ticks = MathF.Abs(wheel);
        if (ticks >= 120) ticks /= 120;
        return MathF.CopySign(ticks * SanitizeStep(step), nativeDelta);
    }

    internal float WheelInput(ShoulderProfile profile, float nativeDistance, int wheel)
    {
        if (nativeDistance == lastWritten) return lastWritten;
        var path = profile.Path;
        var length = path.Length;
        if (length <= 0.00001f) return lastWritten;
        var fraction = Travel(nativeDistance - lastWritten, wheel, profile.WheelStep) / length;
        if (path.Planar)
        {
            planarProgress ??= path.PlanarProgress;
            profile.PlanarProgress = Math.Clamp(path.PlanarProgress + fraction, 0, 1);
            WheelUsed = true;
            return lastWritten;
        }
        return lastWritten + fraction * (path.End.Z - path.Start.Z);
    }

    internal float Update(float nativeDistance, float nativeMin, float nativeMax, float min, float max, float blend,
        float offset = 0)
    {
        (min, max) = Range(min, max);
        Selected = Math.Clamp(Selected, min, max);
        var low = Math.Clamp(PhysicalDistance(min, offset), nativeMin, nativeMax);
        var high = Math.Clamp(PhysicalDistance(max, offset), nativeMin, nativeMax);
        var target = Math.Clamp(Selected + offset, low, high);
        var delta = Math.Clamp(nativeDistance, nativeMin, nativeMax) - Math.Clamp(lastWritten, nativeMin, nativeMax);
        if (delta != 0)
        {
            WheelUsed = true;
            var scrolled = Math.Clamp(target + delta, low, high);
            if (scrolled != target)
            {
                // Convert actual wheel movement back into the unshifted profile.
                Selected = Math.Clamp(scrolled - offset, min, max);
                target = scrolled;
            }
        }
        // Only the automatic approach can begin outside the shoulder interval.
        // A wheel step takes over from the remembered shoulder distance.
        FramingTarget = WheelUsed || blend >= 1 ? Selected : float.Lerp(original, Selected, blend);
        lastWritten = WheelUsed || blend >= 1 ? target :
            Math.Clamp(float.Lerp(original, target, blend), nativeMin, nativeMax);
        return lastWritten;
    }
}
