
namespace RDA.AutoRepair.BL
{
    public class Washer : List<ICleanable>
    {
        public int WashAll()
        {
            foreach (ICleanable item in this)
            {
                item.Clean();
            }

            return Count;
        }

        public int WashDirtyOnly()
        {
            int count = 0;
            foreach (ICleanable item in this)
            {
                if (!item.IsClean)
                {
                    item.Clean();
                    count++;
                }
            }
            return count;
        }

        public int WashWith(CleaningType type)
        {
            int count = 0;
            foreach (ICleanable item in this)
            {
                if (item.CleaningType == type)
                {
                    item.Clean();
                    count++;
                }
            }
            return count;
        }
    }
}
