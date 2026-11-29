
namespace PotatoLib.Common
{
    public class SingletonBase<T> where T : class, new()
    {
        private static T mInstance = null;

        public static T Instance
        {
            get
            {
                if (mInstance == null)
                    mInstance = new T();

                return mInstance;
            }
        }
    }
}
