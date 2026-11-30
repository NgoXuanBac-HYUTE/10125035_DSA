using System;

class Program
{
    static void Main()
    {
        int[] nums = { 5, 1, 1, 2, 0, 0 };
        Console.WriteLine("Mang ban dau: " + string.Join(", ", nums));

        SortArray(nums);

        Console.WriteLine("Mang sau khi sap xep: " + string.Join(", ", nums));
    }

    public static int[] SortArray(int[] nums)
    {
        if (nums.Length <= 1) return nums;
        MergeSort(nums, 0, nums.Length - 1);
        return nums;
    }

    static void MergeSort(int[] nums, int left, int right)
    {
        if (left >= right) return;

        int mid = left + (right - left) / 2;
        MergeSort(nums, left, mid);
        MergeSort(nums, mid + 1, right);
        Merge(nums, left, mid, right);
    }

    static void Merge(int[] nums, int left, int mid, int right)
    {
        int[] temp = new int[right - left + 1];
        int i = left;
        int j = mid + 1;
        int k = 0;

        while (i <= mid && j <= right)
        {
            if (nums[i] <= nums[j])
                temp[k++] = nums[i++];
            else
                temp[k++] = nums[j++];
        }

        while (i <= mid)
            temp[k++] = nums[i++];

        while (j <= right)
            temp[k++] = nums[j++];

        for (int p = 0; p < temp.Length; p++)
            nums[left + p] = temp[p];
    }
}
