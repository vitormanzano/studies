namespace MergeSortedArray;

public class MergeSortedArray
{
    public void Merge(int[] nums1, int m, int[] nums2, int n)
    {
        var midIndex = m - 1;
        var nIndex = n - 1;
        var right = m + n - 1;

        while (nIndex >= 0)
        {
            if (midIndex >= 0 && nums1[midIndex] > nums2[nIndex])
            {
                nums1[right] = nums1[midIndex];
                midIndex--;
            }
            else
            {
                nums1[right] = nums2[nIndex];
                nIndex--;
            }
            right--;
        }
    }
}
