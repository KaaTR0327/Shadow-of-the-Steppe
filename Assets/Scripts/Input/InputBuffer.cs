namespace Steppe
{
    public sealed class InputBuffer
    {
        readonly Move[] queue = new Move[3];
        readonly int[] expiry = new int[3];
        int first, count, tick;
        public Move Next => count==0 ? Move.None : queue[first];
        public void Push(Move move,int framesToCancel=0)
        {
            tick++;
            while (count>0 && expiry[first] < tick) Pop();
            if (move==Move.None || count==queue.Length) return;
            int end = (first+count)%queue.Length;
            queue[end] = move;
            expiry[end] = tick+System.Math.Max(19,framesToCancel)+count*24;
            count++;
        }
        public void Pop()
        {
            if (count==0) return;
            first = (first+1)%queue.Length;
            count--;
        }
    }
}
