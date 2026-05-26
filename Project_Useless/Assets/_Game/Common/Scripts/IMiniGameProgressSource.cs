namespace UselessMasters.Common
{
    public interface IMiniGameProgressSource
    {
        MiniGameProgressSnapshot GetProgressSnapshot();
    }
}
