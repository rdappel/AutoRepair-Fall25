
namespace RDA.AutoRepair.BL
{
    public enum CleaningType
    {
        Soap,
        Scrub,
        Chemical
    }


    public interface ICleanable
    {
        CleaningType CleaningType { get; set; }

        bool IsClean { get; set; }

        void Clean();
    }
}
