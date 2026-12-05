using UnityEngine;

namespace EchoMountain.Riding
{
    public enum LandingOutcome { Clean, Recover, Bail }

    public static class LabLandingRules
    {
        // The alignment uses absolute board/travel direction: switch and regular are equivalent.
        public static LandingOutcome Evaluate(float uprightAlignment, float travelAlignment,
            float tangentSpeed, float impactSpeed, float residualSpin, int supportingProbes)
        {
            if (!IsFinite(uprightAlignment) || !IsFinite(travelAlignment) || !IsFinite(tangentSpeed) ||
                !IsFinite(impactSpeed) || !IsFinite(residualSpin) || supportingProbes < 1)
                return LandingOutcome.Bail;
            float direction = tangentSpeed < 1f ? 1f : Mathf.Abs(travelAlignment);
            if (supportingProbes >= 2 && uprightAlignment >= 0.87f && direction >= 0.75f &&
                impactSpeed <= 5.5f && residualSpin <= 4f)
                return LandingOutcome.Clean;
            // A slow sideways skid can be ridden out. The same board angle at speed can catch an edge.
            float sidewaysSpeed = tangentSpeed * Mathf.Sqrt(Mathf.Max(0f, 1f - direction * direction));
            // A well aligned board can ride out a harder downhill impact when most
            // of its speed is along the snow and the rider has stopped rotating.
            bool glancing = uprightAlignment >= 0.92f && direction >= 0.9f && residualSpin <= 2f
                && impactSpeed <= 0.72f * tangentSpeed;
            float recoverableImpact = glancing ? 11f : 9f;
            if (uprightAlignment >= 0.6f && (direction >= 0.25f || sidewaysSpeed <= 3f)
                && impactSpeed <= recoverableImpact && residualSpin <= 10f)
                return LandingOutcome.Recover;
            return LandingOutcome.Bail;
        }

        private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
