using UnityEngine;
using System.Text;

namespace EchoMountain.Riding
{
    public enum BoardGrab { None, Indy, Melon }

    public sealed class TrickScore
    {
        private const float GrabHold = 0.15f;
        private const float ChainWindow = 8f;
        private float previousHeading;
        private float rotation;
        private float currentHold, indyHold, melonHold;
        private int previousSpin;
        private int previousFlip;
        private float flipRotation;
        private int railPoints, previousRail;
        private BoardGrab previousGrab;
        private readonly StringBuilder completedTricks = new();
        public string CompletedTricks => completedTricks.ToString();

        public float AirTime { get; private set; }
        public string LiveName
        {
            get
            {
                int flips = CompletedFlip(), spin = SpinDegrees();
                string count = Mathf.Abs(flips) == 2 ? "Double " : Mathf.Abs(flips) == 3 ? "Triple " : Mathf.Abs(flips) > 3 ? Mathf.Abs(flips) + "x " : "";
                string name = flips == 0 ? "" : count + (flips > 0 ? "Frontflip" : "Backflip");
                if (spin > 0) name += (name.Length > 0 ? " + " : "") + spin;
                if (CurrentGrab != BoardGrab.None) name += (name.Length > 0 ? " + " : "") + CurrentGrab;
                return name.Length > 0 ? name : "Airtime";
            }
        }
        public bool IsAirborne { get; private set; }
        public float Rotation => rotation;
        public float FlipRotation => flipRotation;
        public BoardGrab CurrentGrab { get; private set; }
        public int Points { get; private set; }
        public int Chain { get; private set; }
        public float ChainTime { get; private set; }
        public float Multiplier => 1f + 0.25f * Mathf.Max(0, Chain - 1);
        public int LastAward { get; private set; }
        public string Feedback { get; private set; } = "";
        public float FeedbackTime { get; private set; }
        public int PendingPoints => IsAirborne ? BasePoints(SpinDegrees(), GrabHeld(), CompletedFlip()) + railPoints : 0;

        internal void SampleFlip(float degrees) => flipRotation = degrees;

        internal void BeginGrind(float heading)
        {
            IsAirborne = true;
            previousHeading = heading;
            CurrentGrab = BoardGrab.None;
            currentHold = 0f;
        }

        internal void FinishGrind(float heading, float duration)
        {
            previousHeading = heading;
            if (duration >= 0.2f)
                railPoints += Mathf.Min(180, Mathf.RoundToInt(65f + 55f * duration));
        }

        public void Tick(float seconds)
        {
            ChainTime = Mathf.Max(0f, ChainTime - seconds);
            FeedbackTime = Mathf.Max(0f, FeedbackTime - seconds);
            if (ChainTime == 0f) Chain = 0;
        }

        public void SampleAir(float heading, BoardGrab grab, float seconds, bool trackSpin = true)
        {
            AirTime += Mathf.Max(0f, seconds);
            if (!IsAirborne)
            {
                IsAirborne = true;
                previousHeading = heading;
            }

            if (trackSpin) TrackHeading(heading);
            else previousHeading = heading;
            if (grab != CurrentGrab) currentHold = 0f;
            CurrentGrab = grab;
            if (grab == BoardGrab.None) return;

            currentHold += seconds;
            if (grab == BoardGrab.Indy) indyHold = Mathf.Max(indyHold, currentHold);
            if (grab == BoardGrab.Melon) melonHold = Mathf.Max(melonHold, currentHold);
        }

        public void Land(float heading, LandingOutcome outcome)
        {
            if (!IsAirborne) return;

            TrackHeading(heading);
            int spin = SpinDegrees();
            int flip = CompletedFlip();
            BoardGrab grab = GrabHeld();
            int rail = railPoints;
            int basis = BasePoints(spin, grab, flip) + rail;
            CancelAir();
            if (outcome == LandingOutcome.Bail)
            {
                LastAward = 0;
                Chain = 0;
                ChainTime = 0f;
                Feedback = "Bailed / Bail / 0 pts";
                FeedbackTime = 2.8f;
                return;
            }

            if (basis == 0) return;
            bool repeated = spin == previousSpin && flip == previousFlip && grab == previousGrab &&
                (rail > 0) == (previousRail > 0);
            bool clean = outcome == LandingOutcome.Clean;
            Chain = clean ? repeated ? 1 : Mathf.Min(Chain + 1, 4) : 0;
            ChainTime = clean ? ChainWindow : 0f;

            LastAward = Mathf.RoundToInt(basis * (clean ? 1f : 0.5f) * (repeated ? 0.6f : 1f) * Multiplier);
            Points += LastAward;
            previousSpin = spin;
            previousFlip = flip;
            previousGrab = grab;
            previousRail = rail;

            string trick = spin == 0 ? (grab == BoardGrab.None ? "" : grab.ToString())
                : grab == BoardGrab.None ? spin.ToString() : $"{spin} {grab}";
            if (flip != 0)
            {
                string name = (Mathf.Abs(flip) > 1 ? Mathf.Abs(flip) + "x " : "") + (flip > 0 ? "Frontflip" : "Backflip");
                trick = trick.Length == 0 ? name : $"{name} + {trick}";
            }
            if (rail > 0) trick = trick.Length == 0 ? "Grind" : $"Grind + {trick}";
            string landing = clean ? repeated ? "Repeat" : "Clean" : "Recovered";
            Feedback = $"Banked +{LastAward} / {Multiplier:0.0}x\n{trick} / {landing}";
            FeedbackTime = 2.8f;
            if (completedTricks.Length < 1800)
            {
                if (completedTricks.Length > 0) completedTricks.Append("; ");
                completedTricks.Append(trick).Append(" +").Append(LastAward);
            }
        }

        public void CancelAir()
        {
            IsAirborne = false;
            AirTime = 0f;
            railPoints = 0;
            CurrentGrab = BoardGrab.None;
            rotation = flipRotation = currentHold = indyHold = melonHold = 0f;
        }

        public void Reset(bool preservePoints = false)
        {
            CancelAir();
            if (!preservePoints)
            {
                completedTricks.Clear();
                Points = previousSpin = previousFlip = previousRail = 0;
                previousGrab = BoardGrab.None;
            }
            Chain = LastAward = 0;
            ChainTime = FeedbackTime = 0f;
            Feedback = "";
        }

        private void TrackHeading(float heading)
        {
            rotation += Mathf.DeltaAngle(previousHeading, heading);
            previousHeading = heading;
        }

        private int SpinDegrees()
        {
            float angle = Mathf.Abs(rotation);
            if (angle > 390f) return Mathf.FloorToInt((angle + 30f) / 180f) * 180;
            if (Mathf.Abs(angle - 360f) <= 30f) return 360;
            if (Mathf.Abs(angle - 180f) <= 30f) return 180;
            return 0;
        }

        private BoardGrab GrabHeld()
        {
            if (indyHold >= GrabHold && indyHold >= melonHold) return BoardGrab.Indy;
            return melonHold >= GrabHold ? BoardGrab.Melon : BoardGrab.None;
        }

        private int CompletedFlip() => Mathf.Abs(flipRotation) >= 335f ? Mathf.FloorToInt((Mathf.Abs(flipRotation) + 25f) / 360f) * (int)Mathf.Sign(flipRotation) : 0;

        private static int BasePoints(int spin, BoardGrab grab, int flip) =>
            spin + (300 * Mathf.Abs(flip)) + (grab == BoardGrab.Indy ? 80 : grab == BoardGrab.Melon ? 90 : 0);
    }
}
