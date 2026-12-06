using UnityEngine;

namespace EchoMountain.Riding
{
    public enum LandingOutcome { Clean, Recover, Bail }

    public static class LabLandingRules
    {
        // The alignment uses absolute board/travel direction: switch and regular are equivalent.
        public static LandingOutcome Evaluate(float uprightAlignment, float travelAlignment,
            float tangentSpeed, float impactSpeed, float residualSpin, int supportingProbes,
            float trickForgiveness = 0f, float cleanImpactLimit = 5.5f)
        {
            if (!IsFinite(uprightAlignment) || !IsFinite(travelAlignment) || !IsFinite(tangentSpeed) ||
                !IsFinite(impactSpeed) || !IsFinite(residualSpin) || !IsFinite(trickForgiveness) ||
                !IsFinite(cleanImpactLimit) || supportingProbes < 1)
                return LandingOutcome.Bail;
            trickForgiveness = Mathf.Clamp01(trickForgiveness);
            float direction = tangentSpeed < 1f ? 1f : Mathf.Abs(travelAlignment);
            if (supportingProbes >= 2 && uprightAlignment >= 0.87f && direction >= 0.75f &&
                impactSpeed <= Mathf.Clamp(cleanImpactLimit, 5.5f, 7.5f) && residualSpin <= 4f)
                return LandingOutcome.Clean;
            // A slow sideways skid can be ridden out. The same board angle at speed can catch an edge.
            float sidewaysSpeed = tangentSpeed * Mathf.Sqrt(Mathf.Max(0f, 1f - direction * direction));
            // A well aligned board can ride out a harder downhill impact when most
            // of its speed is along the snow and the rider has stopped rotating.
            bool glancing = uprightAlignment >= 0.92f && direction >= 0.9f && residualSpin <= 2f
                && impactSpeed <= 0.72f * tangentSpeed;
            float recoverableImpact = glancing ? Mathf.Lerp(11f, 14f, trickForgiveness) : Mathf.Lerp(9f, 12f, trickForgiveness);
            if (uprightAlignment >= RecoveryUpright(trickForgiveness) &&
                (direction >= Mathf.Lerp(0.25f, 0.15f, trickForgiveness) || sidewaysSpeed <= Mathf.Lerp(3f, 5f, trickForgiveness))
                && impactSpeed <= recoverableImpact && residualSpin <= Mathf.Lerp(10f, 16f, trickForgiveness))
                return LandingOutcome.Recover;
            return LandingOutcome.Bail;
        }

        internal static float RecoveryUpright(float trickForgiveness) => Mathf.Lerp(0.6f, 0.45f, Mathf.Clamp01(trickForgiveness));

        private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
