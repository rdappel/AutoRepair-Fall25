namespace RDA.AutoRepair.BL
{
    public class Blender : ICleanable
    {
        public CleaningType CleaningType { get; set; }

        public bool IsClean { get; set; } = false;

        public void Clean()
        {
            // scrub scrub scrub rinse
            IsClean = true;
        }

        public void Blend() { }
    }
}
