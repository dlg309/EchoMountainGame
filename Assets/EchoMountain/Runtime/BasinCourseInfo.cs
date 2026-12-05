namespace EchoMountain.Riding
{
    public static class BasinCourseInfo
    {
        public static string Focus(int dropIn) => dropIn == 0 ? "Focus: Airtime and Style." : dropIn == 1 ? "Focus: Flow, Carving, and Speed Control." : "Focus: Grinds, Slides, and Technical Jibbing.";
        public static string ParkTier(float z) => z < 420f ? "Easy" : z < 565f ? "Medium" : "Hard";

        public static string Description(int dropIn, float z) => dropIn switch
        {
            0 => "BIG AIR / Hard\nA monumental ramp for massive jumps and extended mid-air tricks.\nFocus: Airtime and Style.",
            1 => "GUIDED RUN / Medium\nA winding, natural S-shaped course guided by safety barriers.\nFocus: Flow, Carving, and Speed Control.",
            _ => "PROGRESSIVE JIB PARK / " + ParkTier(z) + "\nSequential features: Easy > Medium > Hard.\nFocus: Grinds, Slides, and Technical Jibbing."
        };
    }
}
