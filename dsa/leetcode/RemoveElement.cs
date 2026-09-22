namespace RemoveElement;

public class RemoveElement
{
    public int RemoveElement(int[] nums, int val)
    {
        var k = 0;
        for (int i = 0, j = nums.Length; i < j; i++)
        {
            if (nums[i] != val)
            {
                nums[k] = nums[i];
                k++;
            }
        }
        return k;

    }
}
