namespace LLFS.LionsChat.Domain.Security
{
    internal class SymmetricSecurityKey
    {
        private byte[] key;

        public SymmetricSecurityKey(byte[] key)
        {
            this.key = key;
        }
    }
}